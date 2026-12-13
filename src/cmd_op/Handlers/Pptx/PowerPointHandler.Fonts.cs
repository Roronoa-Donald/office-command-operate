// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0

using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Presentation;
using CmdOp.Core;
using Drawing = DocumentFormat.OpenXml.Drawing;

namespace CmdOp.Handlers;

// Font resolution for the text-fit estimate. A face resolves in this order:
// theme token → embedded font in the package → installed font on this host.
// If none of them produces real head/hhea/OS2 tables the fit estimate is
// reported as unverified (font_missing) instead of silently passing against
// a substitute — a number computed from the wrong face says nothing about
// whether the deck's text fits.
public partial class PowerPointHandler
{
    private Dictionary<string, Dictionary<string, string>>? _themeFontCache;
    private Dictionary<string, byte[]>? _embeddedFontCache;

    private static string FaceKey(string family, bool bold, bool italic) =>
        $"{family.ToLowerInvariant()}|{(bold ? 1 : 0)}|{(italic ? 1 : 0)}";

    private static readonly XNamespace PmlNs =
        "http://schemas.openxmlformats.org/presentationml/2006/main";
    private static readonly XNamespace RelNs =
        "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

    /// <summary>
    /// Theme font slots for the given slide's master theme, keyed by the
    /// literal tokens OOXML puts in a run's typeface (+mj-lt, +mn-ea, …).
    /// A malformed theme yields an empty map (tokens then stay unresolved).
    /// </summary>
    private Dictionary<string, string> GetSlideThemeFonts(SlidePart? slidePart)
    {
        var themePart = slidePart?.SlideLayoutPart?.SlideMasterPart?.ThemePart;
        var cacheKey = themePart?.Uri.OriginalString ?? "<none>";
        _themeFontCache ??= new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        if (_themeFontCache.TryGetValue(cacheKey, out var cached)) return cached;

        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        Drawing.FontScheme? fs = null;
        try { fs = themePart?.Theme?.ThemeElements?.FontScheme; }
        catch (System.Xml.XmlException) { /* malformed theme: no resolvable slots */ }

        if (fs != null)
        {
            void Put(string token, string? typeface)
            {
                if (!string.IsNullOrWhiteSpace(typeface)) map[token] = typeface!;
            }
            if (fs.MajorFont is { } major)
            {
                Put("+mj-lt", major.LatinFont?.Typeface?.Value);
                Put("+mj-ea", major.EastAsianFont?.Typeface?.Value);
                Put("+mj-cs", major.ComplexScriptFont?.Typeface?.Value);
            }
            if (fs.MinorFont is { } minor)
            {
                Put("+mn-lt", minor.LatinFont?.Typeface?.Value);
                Put("+mn-ea", minor.EastAsianFont?.Typeface?.Value);
                Put("+mn-cs", minor.ComplexScriptFont?.Typeface?.Value);
            }
        }

        _themeFontCache[cacheKey] = map;
        return map;
    }

    /// <summary>
    /// Fonts embedded in the deck (ppt/fonts/*.fntdata, declared by
    /// p:embeddedFontLst in presentation.xml). Keyed by family + style slot.
    /// fntdata is plain TTF/OTF/TTC — head/hhea/OS2 parse with no install.
    /// </summary>
    private Dictionary<string, byte[]> GetEmbeddedFonts()
    {
        if (_embeddedFontCache != null) return _embeddedFontCache;
        var map = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        _embeddedFontCache = map;

        var presentationPart = _doc.PresentationPart;
        if (presentationPart == null) return map;

        XDocument presDoc;
        try
        {
            using var stream = presentationPart.GetStream(System.IO.FileMode.Open, System.IO.FileAccess.Read);
            presDoc = XDocument.Load(stream);
        }
        catch { return map; }

        foreach (var embedded in presDoc.Descendants(PmlNs + "embeddedFont"))
        {
            var family = (string?)embedded.Element(PmlNs + "font")?.Attribute("typeface");
            if (string.IsNullOrWhiteSpace(family)) continue;

            foreach (var slot in embedded.Elements())
            {
                bool bold, italic;
                switch (slot.Name.LocalName)
                {
                    case "regular": bold = false; italic = false; break;
                    case "bold": bold = true; italic = false; break;
                    case "italic": bold = false; italic = true; break;
                    case "boldItalic": bold = true; italic = true; break;
                    default: continue;
                }

                var relId = (string?)slot.Attribute(RelNs + "id");
                if (string.IsNullOrEmpty(relId)) continue;
                try
                {
                    using var fs = presentationPart.GetPartById(relId)
                        .GetStream(System.IO.FileMode.Open, System.IO.FileAccess.Read);
                    using var ms = new MemoryStream();
                    fs.CopyTo(ms);
                    map[FaceKey(family!, bold, italic)] = ms.ToArray();
                }
                catch { /* dangling/unreadable font part: treated as not embedded */ }
            }
        }
        return map;
    }

    /// <summary>
    /// PowerPoint single-spacing pitch for one face: installed font first,
    /// then the package's embedded copy. False = no real metrics on this host.
    /// </summary>
    private bool TryGetFacePitch(string? family, bool bold, bool italic, out double pitch)
    {
        pitch = 0;
        if (string.IsNullOrWhiteSpace(family)) return false;
        if (FontMetricsReader.TryGetPitchRatio(family!, out pitch)) return true;

        var embedded = GetEmbeddedFonts();
        if (embedded.Count == 0) return false;
        // Exact style first; PowerPoint synthesizes the missing weight/slant
        // from the nearest embedded slot, whose line pitch is what renders.
        foreach (var (b, i) in new[] { (bold, italic), (bold, false), (false, italic), (false, false) })
        {
            if (embedded.TryGetValue(FaceKey(family!, b, i), out var data)
                && FontMetricsReader.TryGetPitchRatio(data, 0, out pitch))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Distinct faces the shape's text draws in, in first-use order. Absent
    /// run/paragraph typefaces fall back to the theme's minor latin/eastAsian
    /// slot, which is what PowerPoint renders for them. Unresolvable theme
    /// tokens are kept verbatim so the caller reports them as missing instead
    /// of silently dropping the run.
    /// </summary>
    internal List<TextFitFace> CollectTextFaces(Shape shape, SlidePart? slidePart)
    {
        var faces = new List<TextFitFace>();
        var textBody = shape.TextBody;
        if (textBody == null) return faces;

        var theme = GetSlideThemeFonts(slidePart);
        var seen = new HashSet<string>(StringComparer.Ordinal);

        string? Resolve(string? typeface)
        {
            if (string.IsNullOrWhiteSpace(typeface)) return null;
            var tf = typeface!.Trim();
            if (!tf.StartsWith("+", StringComparison.Ordinal)) return tf;
            return theme.TryGetValue(tf, out var resolved) ? resolved : tf;
        }

        void Add(string? family, bool bold, bool italic)
        {
            if (string.IsNullOrWhiteSpace(family)) return;
            if (!seen.Add(FaceKey(family!, bold, italic))) return;
            faces.Add(new TextFitFace(family!, bold, italic));
        }

        foreach (var para in textBody.Elements<Drawing.Paragraph>())
        {
            var paraDef = para.ParagraphProperties?.GetFirstChild<Drawing.DefaultRunProperties>();
            foreach (var child in para.ChildElements)
            {
                Drawing.RunProperties? rp = child switch
                {
                    Drawing.Run run => run.RunProperties,
                    Drawing.Field fld => fld.RunProperties,
                    _ => null
                };
                if (child is not Drawing.Run && child is not Drawing.Field) continue;

                bool bold = (rp?.Bold?.Value ?? paraDef?.Bold?.Value) == true;
                bool italic = (rp?.Italic?.Value ?? paraDef?.Italic?.Value) == true;

                var latin = Resolve(rp?.GetFirstChild<Drawing.LatinFont>()?.Typeface?.Value
                                 ?? paraDef?.GetFirstChild<Drawing.LatinFont>()?.Typeface?.Value)
                         ?? (theme.TryGetValue("+mn-lt", out var minorLatin) ? minorLatin : null);
                var ea = Resolve(rp?.GetFirstChild<Drawing.EastAsianFont>()?.Typeface?.Value
                              ?? paraDef?.GetFirstChild<Drawing.EastAsianFont>()?.Typeface?.Value)
                      ?? (theme.TryGetValue("+mn-ea", out var minorEa) ? minorEa : null)
                      ?? latin;

                Add(latin, bold, italic);
                Add(ea, bold, italic);
            }
        }
        return faces;
    }
}
