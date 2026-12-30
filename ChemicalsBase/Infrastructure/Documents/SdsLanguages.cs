// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ChemicalsBase.Infrastructure.Documents;

/// <summary>The SDS languages the register harvests, and how language codes are normalised.</summary>
public static class SdsLanguages
{
    public static readonly IReadOnlyList<string> Phase1 = ["da", "en"];

    // EU/EEA languages the flutter-chemistry app ships (lib/l10n): no tr/uk, no ga/mt (not in the app).
    public static readonly IReadOnlyList<string> DefaultPhase2 =
        ["bg", "cs", "de", "el", "es", "et", "fi", "fr", "hr", "hu", "is", "it", "lt", "lv", "nl", "no", "pl", "pt", "ro", "sk", "sl", "sv"];

    /// <summary>Harvest attempts per (chemical, language) before it counts as exhausted.</summary>
    public const int DefaultAttemptsBeforeExhausted = 3;

    private static readonly HashSet<string> Known = [.. Phase1, .. DefaultPhase2];

    /// <summary>
    /// "DA" → "da", "nb"/"nn" → "no", "pt-BR" → "pt"; a code outside Phase1 + DefaultPhase2 (or null/blank) → null.
    /// </summary>
    public static string? Normalize(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return null;
        }

        var primary = code.Trim().Split('-', '_')[0].ToLowerInvariant();
        if (primary is "nb" or "nn")
        {
            primary = "no";
        }

        return Known.Contains(primary) ? primary : null;
    }
}
