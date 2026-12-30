// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using ChemicalsBase.Infrastructure.Data.Enums;

namespace ChemicalsBase.Infrastructure.Documents;

/// <summary>
/// A document to write through <see cref="ChemicalDocumentWriter"/>. Automation passes
/// <see cref="ChemicalDocumentStatus.PendingReview"/>; <see cref="ChemicalDocumentStatus.Active"/> is accepted only from
/// with a named <see cref="ReviewedBy"/> (staff endpoints pass the caller).
/// </summary>
public sealed record NewChemicalDocument(
    int ChemicalId, ChemicalDocumentType Type, ChemicalDocumentSource Source, ChemicalDocumentStatus Status, byte[] Pdf,
    string? SourceUrl = null, string? SourceFileId = null, string? SourceFileName = null, string? SourcePackaging = null,
    int? SourceProductId = null, string? SourceAdapter = null, DateTime? SourceRevisionDate = null, string? SourceRevision = null,
    int? ValidationScore = null, string? ValidationNotes = null, string? ReviewedBy = null, string? Language = null)
{
    /// <summary>The staff caller (<see cref="ReviewedBy"/>), or null when blank: then the write is automation,
    /// whatever <see cref="Source"/> says.</summary>
    internal string? Reviewer => ChemicalDocumentWriter.ReviewerOf(ReviewedBy);
}
