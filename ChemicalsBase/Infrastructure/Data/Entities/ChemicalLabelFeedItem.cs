// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using ChemicalsBase.Infrastructure.Data.Enums;

namespace ChemicalsBase.Infrastructure.Data.Entities;

/// <summary>
/// Feed-only shape of a tenant-visible label (Type Label or MinorUseInstructions, Status Active).
/// Lives in .Entities ON PURPOSE: PnBase.MapVersion skips properties whose type name contains
/// "ChemicalsBase.Infrastructure.Data.Entities", so Chemical.Labels is never copied to ChemicalVersion.
/// </summary>
public sealed class ChemicalLabelFeedItem
{
    public ChemicalDocumentType Type { get; set; }

    /// <summary>The document's ContentMd5.</summary>
    public string FileName { get; set; } = "";

    public string? Packaging { get; set; }

    public DateTime? RevisionDate { get; set; }

    public string? Revision { get; set; }
}
