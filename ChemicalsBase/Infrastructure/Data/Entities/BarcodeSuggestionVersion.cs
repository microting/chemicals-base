// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;
using ChemicalsBase.Infrastructure.Data.Enums;

namespace ChemicalsBase.Infrastructure.Data.Entities;

/// <summary>History row written by PnBase.MapVersion on every Create/Update.</summary>
public class BarcodeSuggestionVersion : PnBase
{
    public int BarcodeSuggestionId { get; set; }

    [StringLength(14)]
    public string Barcode { get; set; } = string.Empty;

    public int? ChemicalId { get; set; }

    public int? ProductId { get; set; }

    [StringLength(50)]
    public string CustomerNo { get; set; } = string.Empty;

    [StringLength(255)]
    public string UserName { get; set; } = string.Empty;

    [StringLength(255)]
    public string UserEmail { get; set; } = string.Empty;

    [StringLength(255)]
    public string? LabelPhotoFileName { get; set; }

    public BarcodeSuggestionStatus Status { get; set; }

    [StringLength(50)]
    public string? RejectReason { get; set; }

    public int? ApprovedChemicalId { get; set; }

    public int? ApprovedProductId { get; set; }

    [StringLength(255)]
    public string? ReviewedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }
}
