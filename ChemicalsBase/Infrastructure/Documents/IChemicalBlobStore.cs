// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ChemicalsBase.Infrastructure.Documents;

/// <summary>The PDF blob store (S3 in production). Keys are "&lt;lowercase md5&gt;.pdf".</summary>
public interface IChemicalBlobStore
{
    Task PutAsync(Stream content, string key);

    Task<bool> ExistsAsync(string key);

    Task<byte[]?> GetAsync(string key);
}
