// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;
using ChemicalsBase.Infrastructure.Data.Enums;

namespace ChemicalsBase.Infrastructure.Data.Entities;

/// <summary>
/// One file a producer sent in (many PDFs or one zip per upload batch), waiting to be matched to a register
/// chemical. Every change is versioned.
/// </summary>
public class DocumentInboxItem : PnBase
{
    /// <summary>One upload (many PDFs or one zip).</summary>
    [StringLength(36)]
    public string BatchId { get; set; } = "";

    /// <summary>Entry name with any path stripped.</summary>
    [StringLength(255)]
    public string OriginalFileName { get; set; } = "";

    /// <summary>Blob key is "&lt;md5&gt;.pdf"; "" when NotPdf.</summary>
    [StringLength(32)]
    public string ContentMd5 { get; set; } = "";

    public long SizeBytes { get; set; }

    /// <summary>Sds / Label from the classifier.</summary>
    public ChemicalDocumentType? DetectedType { get; set; }

    [StringLength(8)]
    public string? DetectedLanguage { get; set; }

    /// <summary>
    /// SdsLanguageDetector confidence, 0..1. Only meaningful together with the detector's Uncertain flag: 0.5 can mean
    /// "two heading languages" or "Icelandic, profile only", and a profile-only 0.7 is not a heading 1.0.
    /// </summary>
    public double? LanguageConfidence { get; set; }

    /// <summary>The detector's Uncertain flag for DetectedLanguage; read LanguageConfidence together with it.</summary>
    public bool LanguageUncertain { get; set; }

    public int? MatchedChemicalId { get; set; }

    /// <summary>The PendingReview document created on match/assign.</summary>
    public int? ChemicalDocumentId { get; set; }

    public int? MatchScore { get; set; }

    /// <summary>Validator tokens plus top-3 suggestions, e.g. "sugg=12,57,903".</summary>
    [StringLength(1024)]
    public string? MatchNotes { get; set; }

    public DocumentInboxStatus Status { get; set; }

    [StringLength(255)]
    public string UploadedBy { get; set; } = "";

    [StringLength(255)]
    public string? ResolvedBy { get; set; }

    public DateTime? ResolvedAt { get; set; }

    /// <summary>Staff note entered with the upload.</summary>
    [StringLength(255)]
    public string? Note { get; set; }

    /// <summary>Why the item was rejected or how it was resolved.</summary>
    [StringLength(255)]
    public string? ResolutionNote { get; set; }

    /// <summary>The earlier inbox row with the same content, when Status is Duplicate.</summary>
    public int? DuplicateOfInboxItemId { get; set; }
}
