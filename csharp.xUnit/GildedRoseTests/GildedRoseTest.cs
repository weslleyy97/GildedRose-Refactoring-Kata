using Xunit;
using System.Collections.Generic;
using GildedRoseKata;

namespace GildedRoseTests;

public class GildedRoseTest
{
    [Fact]
    public void foo()
    {
        IList<Item> Items = new List<Item> { new Item { Name = "foo", SellIn = 0, Quality = 0 } };
        GildedRose app = new GildedRose(Items);
        app.UpdateQuality();
        Assert.Equal("foo", Items[0].Name);
    }

    [Fact]
    public void NormalItem_AfterSellByDate_QualityDecreasesByTwoEachDay()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Normal Item", SellIn = -1, Quality = 10 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();
        Assert.Equal(-2, items[0].SellIn);
        Assert.Equal(8, items[0].Quality);

        app.UpdateQuality();
        Assert.Equal(-3, items[0].SellIn);
        Assert.Equal(6, items[0].Quality);
    }

    [Fact]
    public void NormalItem_StartingAtSellInZero_QualityDecreasesByTwo()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Normal Item", SellIn = 0, Quality = 10 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(-1, items[0].SellIn);
        Assert.Equal(8, items[0].Quality);
    }

    [Fact]
    public void NormalItem_StartingAtSellInOne_QualityDecreasesByOne()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Normal Item", SellIn = 1, Quality = 10 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(0, items[0].SellIn);
        Assert.Equal(9, items[0].Quality);
    }

    [Fact]
    public void NormalItem_BeforeSellByDateWithZeroQuality_QualityStaysAtZero()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Normal Item", SellIn = 2, Quality = 0 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();
        Assert.Equal(1, items[0].SellIn);
        Assert.Equal(0, items[0].Quality);

        app.UpdateQuality();
        Assert.Equal(0, items[0].SellIn);
        Assert.Equal(0, items[0].Quality);
    }

    [Fact]
    public void NormalItem_AfterSellByDateWithZeroQuality_QualityStaysAtZero()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Normal Item", SellIn = -1, Quality = 0 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(-2, items[0].SellIn);
        Assert.Equal(0, items[0].Quality);
    }

    [Fact]
    public void NormalItem_AfterSellByDateWithQualityOne_QualityStopsAtZero()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Normal Item", SellIn = -1, Quality = 1 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(-2, items[0].SellIn);
        Assert.Equal(0, items[0].Quality);
    }

    [Fact]
    public void AgedBrie_BeforeSellByDate_QualityIncreasesByOne()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Aged Brie", SellIn = 10, Quality = 10 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(9, items[0].SellIn);
        Assert.Equal(11, items[0].Quality);
    }

    [Fact]
    public void AgedBrie_StartingAtSellInOne_QualityIncreasesByOne()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Aged Brie", SellIn = 1, Quality = 10 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(0, items[0].SellIn);
        Assert.Equal(11, items[0].Quality);
    }

    [Fact]
    public void AgedBrie_StartingAtSellInZero_QualityIncreasesByTwo()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Aged Brie", SellIn = 0, Quality = 10 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(-1, items[0].SellIn);
        Assert.Equal(12, items[0].Quality);
    }

    [Fact]
    public void AgedBrie_BeforeSellByDateWithQualityFifty_QualityStaysAtFifty()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Aged Brie", SellIn = 10, Quality = 50 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(9, items[0].SellIn);
        Assert.Equal(50, items[0].Quality);
    }

    [Fact]
    public void AgedBrie_AfterSellByDateWithQualityFortyNine_QualityStopsAtFifty()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Aged Brie", SellIn = -1, Quality = 49 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(-2, items[0].SellIn);
        Assert.Equal(50, items[0].Quality);
    }

    [Fact]
    public void Sulfuras_BeforeSellByDate_SellInAndQualityNeverChange()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = 10, Quality = 80 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(10, items[0].SellIn);
        Assert.Equal(80, items[0].Quality);
    }

    [Fact]
    public void Sulfuras_AfterSellByDate_SellInAndQualityNeverChange()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = -1, Quality = 80 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(-1, items[0].SellIn);
        Assert.Equal(80, items[0].Quality);
    }

    [Fact]
    public void BackstagePasses_StartingAtSellInTen_QualityIncreasesByTwo()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 10, Quality = 5 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(9, items[0].SellIn);
        Assert.Equal(7, items[0].Quality);
    }

    [Fact]
    public void BackstagePasses_StartingAtSellInEleven_QualityIncreasesByOne()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 11, Quality = 5 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(10, items[0].SellIn);
        Assert.Equal(6, items[0].Quality);
    }

    [Fact]
    public void BackstagePasses_StartingAtSellInFive_QualityIncreasesByThree()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 5, Quality = 5 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(4, items[0].SellIn);
        Assert.Equal(8, items[0].Quality);
    }

    [Fact]
    public void BackstagePasses_StartingAtSellInSix_QualityIncreasesByTwo()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 6, Quality = 5 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(5, items[0].SellIn);
        Assert.Equal(7, items[0].Quality);
    }

    [Fact]
    public void BackstagePasses_StartingAtSellInOne_QualityIncreasesByThree()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 1, Quality = 10 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(0, items[0].SellIn);
        Assert.Equal(13, items[0].Quality);
    }

    [Fact]
    public void BackstagePasses_StartingAtSellInZero_QualityDropsToZero()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 0, Quality = 10 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(-1, items[0].SellIn);
        Assert.Equal(0, items[0].Quality);
    }

    [Fact]
    public void BackstagePasses_StartingAtSellInTenWithQualityFortyNine_QualityStopsAtFifty()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 10, Quality = 49 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(9, items[0].SellIn);
        Assert.Equal(50, items[0].Quality);
    }

    [Fact]
    public void BackstagePasses_StartingAtSellInFiveWithQualityFortyEight_QualityStopsAtFifty()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 5, Quality = 48 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(4, items[0].SellIn);
        Assert.Equal(50, items[0].Quality);
    }

    [Fact]
    public void Conjured_BeforeSellByDate_QualityDecreasesByTwo()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Conjured Mana Cake", SellIn = 10, Quality = 10 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(9, items[0].SellIn);
        Assert.Equal(8, items[0].Quality);
    }

    [Fact]
    public void Conjured_BeforeSellByDateWithQualityOne_QualityStopsAtZero()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Conjured Mana Cake", SellIn = 10, Quality = 1 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(9, items[0].SellIn);
        Assert.Equal(0, items[0].Quality);
    }

    [Fact]
    public void Conjured_StartingAtSellInZero_QualityDecreasesByFour()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Conjured Mana Cake", SellIn = 0, Quality = 10 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(-1, items[0].SellIn);
        Assert.Equal(6, items[0].Quality);
    }

    [Fact]
    public void Conjured_StartingAtSellInZeroWithQualityThree_QualityStopsAtZero()
    {
        IList<Item> items = new List<Item> { new Item { Name = "Conjured Mana Cake", SellIn = 0, Quality = 3 } };
        GildedRose app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(-1, items[0].SellIn);
        Assert.Equal(0, items[0].Quality);
    }
}