// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;

namespace ChemicalsBase.Infrastructure.Data.Entities;

/// <summary>Plain log row of one SDS harvest attempt for a chemical. Not versioned.</summary>
public class SdsHarvestAttempt
{
    [Key]
    public int Id { get; set; }

    public int ChemicalId { get; set; }

    /// <summary>ISO 639-1 language the attempt searched for.</summary>
    [StringLength(8)]
    public string Language { get; set; } = "";

    public DateTime AttemptedAt { get; set; }

    /// <summary>"candidates" | "no-hit" | "error".</summary>
    [StringLength(32)]
    public string Outcome { get; set; } = "";

    public int Candidates { get; set; }
}
