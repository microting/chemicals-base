// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace ChemicalsBase.Infrastructure.Documents;

/// <summary>How well a candidate PDF fits an <see cref="SdsQuery"/>. Scoring only: keeping or dropping is the caller's.</summary>
/// <param name="IsSds">The classifier says Sds and the text has a section-1 heading of some language.</param>
/// <param name="Language">Detected language (ISO 639-1), or null.</param>
/// <param name="LanguageConfidence">0..1, from <see cref="SdsLanguageDetector"/>.</param>
/// <param name="MatchesTargetLanguage"><paramref name="Language"/> == the query's TargetLanguage.</param>
/// <param name="IdentityMatch">"regno", "regno-family", "name", "trade:&lt;trade name, any ';' removed&gt;", or null.</param>
/// <param name="RevisionDate">The latest plausible date after a revision keyword, print dates excluded
/// (<see cref="RevisionDateParser"/>), or null.</param>
/// <param name="Score">0..100.</param>
/// <param name="Notes">"sds=yes; lang=da(1.00); id=regno; rev=2024-03-01" (plus "lang-uncertain" when flagged).</param>
public sealed record SdsValidation(
    bool IsSds,
    string? Language,
    double LanguageConfidence,
    bool MatchesTargetLanguage,
    string? IdentityMatch,
    DateTime? RevisionDate,
    int Score,
    string Notes);
