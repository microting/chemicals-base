// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ChemicalsBase.Infrastructure.Data.Entities;

/// <summary>
/// Feed-only shape of a tenant-visible SDS in one language (Type Sds, Status Active).
/// Lives in .Entities ON PURPOSE: PnBase.MapVersion skips properties whose type name contains
/// "ChemicalsBase.Infrastructure.Data.Entities", so Chemical.SdsDocuments is never copied to ChemicalVersion.
/// </summary>
public sealed class ChemicalSdsFeedItem
{
    /// <summary>ISO 639-1: "da", "en", "de", …</summary>
    public string Language { get; set; } = "";

    /// <summary>The document's ContentMd5.</summary>
    public string FileName { get; set; } = "";

    public DateTime? RevisionDate { get; set; }

    /// <summary>Set for "da" items that belong to a product (mirrors Products.FileName).</summary>
    public string? ProductName { get; set; }
}
