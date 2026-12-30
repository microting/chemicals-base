// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace ChemicalsBase.Infrastructure.Documents;

/// <summary>
/// What the SDS harvester (service Task 8) and the staff bulk-upload matcher (plugin Task 12j) look for: one chemical,
/// by name, reg.nr. and trade names, in a target language.
/// </summary>
/// <param name="ChemicalId">The chemical the SDS is for.</param>
/// <param name="Name">Product name ("Kvit Q Myrelokkedåse").</param>
/// <param name="RegistrationNo">Danish reg.nr. ("579-14", "364-73-2-2").</param>
/// <param name="TradeNames">Other names the product is sold under (BMD AdditionalTradeNames).</param>
/// <param name="AuthorisationHolderId">The authorisation holder, when known.</param>
public sealed record SdsQuery(
    int ChemicalId,
    string Name,
    string RegistrationNo,
    IReadOnlyList<string> TradeNames,
    int? AuthorisationHolderId)
{
    /// <summary>ISO 639-1 code of the wanted SDS language. Non-positional on purpose (F33).</summary>
    public string TargetLanguage { get; init; } = "da";
}
