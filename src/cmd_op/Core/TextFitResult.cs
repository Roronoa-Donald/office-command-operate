// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0

namespace CmdOp.Core;

/// <summary>
/// Verdict of the pptx text-fit estimate. Ternary on purpose: a fit number
/// computed against a substitute face proves nothing, so "the deck's faces
/// could not be resolved on this machine" must never collapse into the pass
/// branch. Callers surface <see cref="Overflow"/> as <c>text_overflow</c> and
/// <see cref="Unverified"/> as <c>font_missing</c>.
/// </summary>
public enum TextFitStatus
{
    Ok,
    Overflow,
    Unverified
}

/// <summary>
/// One typeface a shape's text draws in, as declared by the run (family plus
/// the run's bold/italic flags). ToString() renders the name an operator can
/// act on: "Arial Narrow (bold italic)".
/// </summary>
public readonly record struct TextFitFace(string Family, bool Bold, bool Italic)
{
    public override string ToString()
    {
        var style = (Bold, Italic) switch
        {
            (true, true) => " (bold italic)",
            (true, false) => " (bold)",
            (false, true) => " (italic)",
            _ => ""
        };
        return Family + style;
    }
}

public sealed record TextFitResult(TextFitStatus Status, string? Message, IReadOnlyList<TextFitFace> MissingFaces)
{
    public static readonly TextFitResult Ok =
        new(TextFitStatus.Ok, null, Array.Empty<TextFitFace>());

    public static TextFitResult Overflow(string message) =>
        new(TextFitStatus.Overflow, message, Array.Empty<TextFitFace>());

    public static TextFitResult Unverified(string message, IReadOnlyList<TextFitFace> missingFaces) =>
        new(TextFitStatus.Unverified, message, missingFaces);
}
