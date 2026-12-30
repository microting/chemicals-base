// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChemicalsBase.Infrastructure.Data.Entities;

/// <summary>
/// One row per chemical, written only by <see cref="Documents.ChemicalDocumentLocks.AcquireAsync"/> to serialise
/// document writers for that chemical across all Galera nodes. Plain bookkeeping: not versioned, no WorkflowState.
/// Cascades away with its chemical.
/// </summary>
public class ChemicalDocumentLock
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ChemicalId { get; set; }

    /// <summary>Number of times the lock was acquired; only bumped so the acquire is a real row write.</summary>
    public long Counter { get; set; }

    public DateTime UpdatedAt { get; set; }
}
