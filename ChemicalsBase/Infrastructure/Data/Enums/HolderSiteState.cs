// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ChemicalsBase.Infrastructure.Data.Enums;

/// <summary>Stored as int. Never renumber: production rows carry these values.</summary>
public enum HolderSiteState
{
    Discovered = 1,
    Verified = 2,
    StaffConfirmed = 3,
    NotFound = 4,
    Disabled = 5,
}
