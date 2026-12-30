// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using ChemicalsBase.Infrastructure;
using ChemicalsBase.Infrastructure.Data.Factories;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using Testcontainers.MariaDb;

namespace ChemicalBase.Tests
{
    [TestFixture]
    public abstract class DbTestFixture
    {
        private ChemicalsDbContext? _dbContext;
        protected ChemicalsDbContext DbContext => _dbContext!;

        /// <summary>For a second, independent context on the same database (e.g. a concurrent writer).</summary>
        protected string ConnectionString => _mariadbTestcontainer.GetConnectionString();
        private const string DatabaseName = "chemical-base-tests";

        private readonly MariaDbContainer _mariadbTestcontainer = new MariaDbBuilder()
            .WithDatabase(
                "chemical-base-tests").WithUsername("bla").WithPassword("secretpassword")
            .Build();

        private void GetContext(string? connectionStr)
        {
            var contextFactory = new ChemicalsContextFactory();
            _dbContext = contextFactory.CreateDbContext(new[] {connectionStr});

            _dbContext?.Database.Migrate();
            _dbContext?.Database.EnsureCreated();
        }

        [SetUp]
        public async Task Setup()
        {

            Console.WriteLine($"{DateTime.Now} : Starting MariaDb Container...");
            await _mariadbTestcontainer.StartAsync();
            Console.WriteLine($"{DateTime.Now} : Started MariaDb Container");

            GetContext(_mariadbTestcontainer.GetConnectionString());

        }

        [TearDown]
        public void TearDown()
        {
            ClearDb();

            _dbContext?.Dispose();
        }

        private void ClearDb()
        {
            var modelNames = new List<string>
            {
                "ActiveSubstances",
                "ActiveSubstanceVersions",
                "Chemicals",
                "ChemicalVersions",
                "ClassificationAndLabelings",
                "ClassificationAndLabelingVersions",
                "AuthorisationHolderVersions",
                "AuthorisationHolders",
                "Addresses",
                "AddressVersions",
                "Clps",
                "ClpVersions",
                "Dpds",
                "DpdVersions",
                "HazardStatements",
                "HazardStatementVersions",
                "LoadTaxes",
                "LoadTaxVersions",
                "Products",
                "ProductVersions",
                "BarcodeSuggestions",
                "BarcodeSuggestionVersions",
                "ChemicalDocuments",
                "ChemicalDocumentVersions",
                "SdsHarvestAttempts",
                "HolderSdsSites",
                "HolderSdsSiteVersions",
                "DocumentInboxItems",
                "DocumentInboxItemVersions",
                "ChemicalDocumentLocks",
            };

            var firstRunNotDone = true;

            foreach (var modelName in modelNames)
            {
                try
                {
                    if (firstRunNotDone)
                    {
                        _dbContext?.Database.ExecuteSqlRaw(
                            $"SET FOREIGN_KEY_CHECKS = 0;TRUNCATE `{DatabaseName}`.`{modelName}`");
                    }
                }
                catch (Exception ex)
                {
                    if (ex.Message == $"Unknown database '{DatabaseName}'")
                    {
                        firstRunNotDone = false;
                    }
                    else
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }

        protected virtual void DoSetup()
        {
        }
    }
}