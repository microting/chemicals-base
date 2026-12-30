// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ChemicalsBase.Infrastructure.Documents;

/// <summary>SDS PDFs are stored as "&lt;md5 of content&gt;.pdf"; Product.FileName holds the md5.</summary>
public static class SdsFileNames
{
    /// <summary>
    /// md5 of zero bytes. UploadPdf produced it for every upload until 2026-09 (it hashed the
    /// stream after copying without rewinding), so a product carrying it has no usable SDS.
    /// </summary>
    public const string EmptyContentMd5 = "d41d8cd98f00b204e9800998ecf8427e";

    public static bool IsMissing(string? fileName) =>
        string.IsNullOrWhiteSpace(fileName) || fileName == EmptyContentMd5;
}
