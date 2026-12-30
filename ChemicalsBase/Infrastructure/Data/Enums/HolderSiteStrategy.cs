// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ChemicalsBase.Infrastructure.Data.Enums;

/// <summary>What the crawler may use on a holder site. Stored as int flags; never renumber.</summary>
[Flags]
public enum HolderSiteStrategy
{
    None = 0,
    Sitemap = 1,
    ListingPage = 2,
    ProductPagePattern = 4,
    SiteSearch = 8,
}
