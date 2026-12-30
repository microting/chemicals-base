// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using ChemicalsBase.Infrastructure.Documents;

namespace ChemicalBase.Tests;

/// <summary>An in-memory IChemicalBlobStore that counts uploads. CI never talks to S3.</summary>
public sealed class InMemoryBlobStore : IChemicalBlobStore
{
    public Dictionary<string, byte[]> Blobs { get; } = new();

    public int PutCount { get; private set; }

    /// <summary>Runs once, at the start of the next PutAsync: lets a test act between a writer's lookup and insert.</summary>
    public Func<Task>? BeforeNextPut { get; set; }

    public async Task PutAsync(Stream content, string key)
    {
        if (BeforeNextPut is { } hook)
        {
            BeforeNextPut = null;
            await hook();
        }

        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer);
        Blobs[key] = buffer.ToArray();
        PutCount++;
    }

    public Task<bool> ExistsAsync(string key) => Task.FromResult(Blobs.ContainsKey(key));

    public Task<byte[]?> GetAsync(string key) =>
        Task.FromResult(Blobs.TryGetValue(key, out var bytes) ? bytes : null);
}
