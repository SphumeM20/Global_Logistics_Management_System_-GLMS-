using GLMS.Domain.Entities;
using GLMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Part2.GLMS.Monolith.Data;

public static class MonolithDataSeeder
{
    public static async Task SeedAsync(MonolithDbContext db)
    {
        if (await db.Clients.AnyAsync()) return;
        var client = new Client { Name = "Cape Freight Brokers", ContactDetails = "ops@capefreight.example", Region = "Africa" };
        db.Clients.Add(client);
        await db.SaveChangesAsync();
        db.Contracts.Add(new Contract
        {
            ClientId = client.Id,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            Status = ContractStatus.Active,
            ServiceLevel = "Gold SLA"
        });
        await db.SaveChangesAsync();
    }
}
