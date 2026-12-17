using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using dWebShop.Domain.Constants;

#nullable disable

namespace dWebShop.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Data-only migration: replaces the digit-suffixed category slugs from the
    /// old import (temeljni-premazi0123...) with slugs that name the parent
    /// category. A row that no longer carries the old slug, or whose target
    /// slug is already taken, is left alone. Old URLs are 301-redirected in
    /// the web app from the same map.
    /// </summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261217130000_RenameLegacyCategorySlugs")]
    public partial class RenameLegacyCategorySlugs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var (oldSlug, newSlug) in LegacyCategorySlugs.OldToNew)
                migrationBuilder.Sql(Rename(oldSlug, newSlug));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var (oldSlug, newSlug) in LegacyCategorySlugs.OldToNew)
                migrationBuilder.Sql(Rename(newSlug, oldSlug));
        }

        // Slugs are [a-z0-9-] only, so inlining them is safe.
        private static string Rename(string from, string to) =>
            $"UPDATE `Categories` SET `Slug` = '{to}' WHERE `Slug` = '{from}' " +
            $"AND NOT EXISTS (SELECT 1 FROM (SELECT `Slug` FROM `Categories`) AS c WHERE c.`Slug` = '{to}');";
    }
}
