// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Security.Cryptography;

namespace ChemicalsBase.Infrastructure.Documents;

/// <summary>Content hashes and blob keys for chemical documents.</summary>
public static class DocumentHashes
{
    /// <summary>Lower-case hex MD5, as stored in ContentMd5 and Products.FileName.</summary>
    public static string Md5Hex(byte[] content) => Convert.ToHexStringLower(MD5.HashData(content));

    /// <summary>Lower-case hex SHA-256.</summary>
    public static string Sha256Hex(byte[] content) => Convert.ToHexStringLower(SHA256.HashData(content));

    /// <summary>The blob store key for a document: "&lt;md5&gt;.pdf".</summary>
    public static string BlobKey(string md5) => $"{md5}.pdf";
}
