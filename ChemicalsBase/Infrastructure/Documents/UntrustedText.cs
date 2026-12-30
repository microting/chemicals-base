// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace ChemicalsBase.Infrastructure.Documents;

/// <summary>Limits for PDF text, which is untrusted: every public text entry point caps its input before any regex.</summary>
internal static class UntrustedText
{
    /// <summary>Only the first this-many characters are read: pages 1–2 of an SDS are far shorter.</summary>
    internal const int MaxScanLength = 64 * 1024;

    /// <summary>Per call of a regex on PDF text; callers treat a timeout as "not found".</summary>
    internal static readonly TimeSpan MatchTimeout = TimeSpan.FromMilliseconds(250);

    /// <summary>The first <see cref="MaxScanLength"/> characters, one fewer when the cut would split a surrogate pair
    /// (a lone surrogate makes string.Normalize throw).</summary>
    internal static string Cap(string text) =>
        text.Length <= MaxScanLength ? text
        : text[..(char.IsHighSurrogate(text[MaxScanLength - 1]) ? MaxScanLength - 1 : MaxScanLength)];
}
