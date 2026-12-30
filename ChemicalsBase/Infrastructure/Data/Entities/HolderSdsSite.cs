// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;
using ChemicalsBase.Infrastructure.Data.Enums;

namespace ChemicalsBase.Infrastructure.Data.Entities;

/// <summary>
/// Staff-editable config telling the SDS crawler where an authorisation holder publishes its SDS.
/// Unique per (AuthorisationHolderId, Domain); every edit is versioned.
/// </summary>
public class HolderSdsSite : PnBase
{
    /// <summary>BMD holder (AuthorisationHolders table).</summary>
    public int AuthorisationHolderId { get; set; }

    /// <summary>e.g. "cidlines.com"; one row per holder+domain.</summary>
    [StringLength(255)]
    public string Domain { get; set; } = "";

    public HolderSiteState State { get; set; }

    /// <summary>What the crawler may use on this site.</summary>
    public HolderSiteStrategy Strategies { get; set; }

    /// <summary>SDS/download list page.</summary>
    [StringLength(1024)]
    public string? ListingPageUrl { get; set; }

    /// <summary>e.g. "https://x.dk/produkt/{slug}".</summary>
    [StringLength(1024)]
    public string? ProductPageUrlTemplate { get; set; }

    /// <summary>e.g. "https://x.dk/search?q={q}".</summary>
    [StringLength(1024)]
    public string? SiteSearchUrlTemplate { get; set; }

    /// <summary>CSS selector for PDF links; null = all a[href$=.pdf].</summary>
    [StringLength(255)]
    public string? LinkSelector { get; set; }

    /// <summary>Comma list of ISO 639-1 codes the site publishes SDS in, e.g. "da,en,de".</summary>
    [StringLength(255)]
    public string? LanguagesOffered { get; set; }

    /// <summary>How the language appears in the site's URLs, e.g. "/{lang}/".</summary>
    [StringLength(255)]
    public string? LanguageUrlPattern { get; set; }

    public DateTime? LastCrawledAt { get; set; }

    public int CandidatesFound { get; set; }

    /// <summary>UTC time discovery/verification last evaluated this site; null = never.</summary>
    public DateTime? CheckedAt { get; set; }

    [StringLength(255)]
    public string? Note { get; set; }
}
