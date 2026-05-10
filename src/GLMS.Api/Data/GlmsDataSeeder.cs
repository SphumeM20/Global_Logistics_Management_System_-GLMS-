using GLMS.Domain.Entities;
using GLMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Api.Data;

public static class GlmsDataSeeder
{
    public static async Task SeedAsync(GlmsDbContext db)
    {
        if (await db.Clients.AnyAsync())
        {
            return;
        }

        var client1 = new Client
        {
            Name = "Cape Freight Brokers",
            ContactDetails = "ops@capefreight.example | +27 21 555 0101",
            Region = "Africa"
        };

        var client2 = new Client
        {
            Name = "EuroBridge Imports",
            ContactDetails = "contracts@eurobridge.example | +44 20 555 0199",
            Region = "Europe"
        };

        db.Clients.AddRange(client1, client2);
        await db.SaveChangesAsync();

        db.Contracts.AddRange(
            new Contract
            {
                ClientId = client1.Id,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 12, 31),
                Status = ContractStatus.Active,
                ServiceLevel = "Gold SLA - 24 hour escalation"
            },
            new Contract
            {
                ClientId = client2.Id,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 12, 31),
                Status = ContractStatus.Expired,
                ServiceLevel = "Standard SLA"
            });

        await db.SaveChangesAsync();
    }
}
