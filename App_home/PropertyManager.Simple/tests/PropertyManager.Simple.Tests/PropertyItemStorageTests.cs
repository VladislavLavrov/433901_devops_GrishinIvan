using Microsoft.EntityFrameworkCore;
using Xunit;
using PropertyManager.Simple.Data;
using PropertyManager.Simple.Models;

namespace PropertyManager.Simple.Tests;

public class PropertyItemStorageTests
{
    [Fact]
    public async Task Added_item_can_be_read_back()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using (var db = new AppDbContext(options))
        {
            db.PropertyItems.Add(new PropertyItem
            {
                Name = "Ноутбук",
                Category = "Техника",
                Cost = 75000m
            });
            await db.SaveChangesAsync();
        }

        await using var read = new AppDbContext(options);
        var item = await read.PropertyItems.SingleAsync();

        Assert.Equal("Ноутбук", item.Name);
        Assert.Equal("Техника", item.Category);
        Assert.Equal(75000m, item.Cost);
    }
}
