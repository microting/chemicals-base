// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace ChemicalsBase.Infrastructure.Documents;

/// <summary>
/// The one shared PDF text extraction (PdfPig): chemicals-base (Tasks 5 and 9), the service and the plugin
/// (12g backfill, 12j bulk upload) all call this copy (F69).
/// </summary>
public static class PdfText
{
    /// <summary>
    /// The text of the first <paramref name="maxPages"/> pages in content order, pages joined by "\n".
    /// "" when the bytes are not a readable PDF (damaged, encrypted, not a PDF, larger than
    /// <see cref="ChemicalDocumentWriter.MaxPdfBytes"/>) or the pages carry no text layer;
    /// callers cannot tell those cases apart (both classify as NoText).
    /// </summary>
    public static string Pages(byte[] pdf, int maxPages)
    {
        ArgumentNullException.ThrowIfNull(pdf);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxPages, 1);
        if (pdf.LongLength > ChemicalDocumentWriter.MaxPdfBytes)
        {
            return ""; // untrusted input above the writer's cap never reaches PdfPig; reads as unreadable
        }

        try
        {
            using var document = PdfDocument.Open(pdf);
            var count = Math.Min(maxPages, document.NumberOfPages);
            var pages = new List<string>(count);
            for (var number = 1; number <= count; number++)
            {
                pages.Add(ContentOrderTextExtractor.GetText(document.GetPage(number)));
            }

            return string.Join("\n", pages);
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            // PdfPig reports a damaged or unsupported file with several exception types (format, encryption,
            // invalid operation, index errors); for the callers each one means "no usable text".
            return "";
        }
    }
}
