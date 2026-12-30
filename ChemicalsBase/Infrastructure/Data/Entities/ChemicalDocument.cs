// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;
using ChemicalsBase.Infrastructure.Data.Enums;

namespace ChemicalsBase.Infrastructure.Data.Entities;

/// <summary>
/// A document (SDS, label, minor-use instructions) attached to a register chemical, with where it came from.
/// Unique per (ChemicalId, Type, ContentMd5) regardless of WorkflowState: a soft-deleted row is revived
/// by Update, never re-created.
/// </summary>
public class ChemicalDocument : PnBase
{
    public int ChemicalId { get; set; }

    /// <summary>Danish Sds: the product it was first accepted onto.</summary>
    public int? ProductId { get; set; }

    public ChemicalDocumentType Type { get; set; }

    public ChemicalDocumentSource Source { get; set; }

    public ChemicalDocumentStatus Status { get; set; }

    /// <summary>ISO 639-1, lower case (SdsLanguages.Normalize); null = unknown.</summary>
    [StringLength(8)]
    public string? Language { get; set; }

    /// <summary>S3 key is "&lt;md5&gt;.pdf", as for SDS today.</summary>
    [StringLength(32)]
    public string ContentMd5 { get; set; } = "";

    [StringLength(64)]
    public string ContentSha256 { get; set; } = "";

    public long SizeBytes { get; set; }

    [StringLength(1024)]
    public string? SourceUrl { get; set; }

    /// <summary>BMD DownloadExternal GUID.</summary>
    [StringLength(64)]
    public string? SourceFileId { get; set; }

    [StringLength(255)]
    public string? SourceFileName { get; set; }

    /// <summary>e.g. "5 L, 4x5 L &amp; 10 L".</summary>
    [StringLength(255)]
    public string? SourcePackaging { get; set; }

    /// <summary>BMD External integer id.</summary>
    public int? SourceProductId { get; set; }

    /// <summary>"bmd" or "site:&lt;HolderSdsSite.Id&gt;:&lt;strategy&gt;".</summary>
    [StringLength(64)]
    public string? SourceAdapter { get; set; }

    public DateTime? SourceRevisionDate { get; set; }

    /// <summary>e.g. "III".</summary>
    [StringLength(16)]
    public string? SourceRevision { get; set; }

    public DateTime RetrievedAt { get; set; }

    public DateTime LastSeenAt { get; set; }

    /// <summary>Last revision re-check.</summary>
    public DateTime? LastCheckedAt { get; set; }

    /// <summary>0..100, candidates only.</summary>
    public int? ValidationScore { get; set; }

    /// <summary>Tokens, e.g. "sds=yes; lang=da(0.92); id=regno; rev=2024-03-01".</summary>
    [StringLength(1024)]
    public string? ValidationNotes { get; set; }

    public bool StaffLocked { get; set; }

    [StringLength(255)]
    public string? ReviewedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    [StringLength(255)]
    public string? ReviewNote { get; set; }
}
