using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    IList<Item> Items;

    public GildedRose(IList<Item> Items)
    {
        this.Items = Items;
    }

    public void UpdateQuality()
    {
        for (var i = 0; i < Items.Count; i++)
        {
            if (Items[i].Name != "Aged Brie" && Items[i].Name != "Backstage passes to a TAFKAL80ETC concert")
            {
                if (Items[i].Name != "Sulfuras, Hand of Ragnaros")
                {
                    DecreaseQuality(Items[i]);
                }

                if (Items[i].Name == "Conjured Mana Cake")
                {
                    DecreaseQuality(Items[i]);
                }
            }
            else
            {
                IncreaseQuality(Items[i]);
                if (Items[i].Name == "Backstage passes to a TAFKAL80ETC concert")
                {
                    if (Items[i].SellIn < 11)
                    {
                        IncreaseQuality(Items[i]);
                    }
                    
                    if (Items[i].SellIn < 6)
                    {
                        IncreaseQuality(Items[i]);
                    }
                }
            }

            if (Items[i].Name != "Sulfuras, Hand of Ragnaros")
            {
                DecreaseSellIn(Items[i]);
            }

            if (Items[i].SellIn < 0)
            {
                if (Items[i].Name != "Aged Brie")
                {
                    if (Items[i].Name != "Backstage passes to a TAFKAL80ETC concert")
                    {
                        if (Items[i].Name != "Sulfuras, Hand of Ragnaros")
                        {
                            DecreaseQuality(Items[i]);
                        }

                        if (Items[i].Name == "Conjured Mana Cake")
                        {
                            DecreaseQuality(Items[i]);
                        }
                    }
                    else
                    {
                        Items[i].Quality = Items[i].Quality - Items[i].Quality;
                    }
                }
                else
                {
                    IncreaseQuality(Items[i]);
                }
            }
        }
    }

    private static bool HasQuality(Item item)
    {
        return item.Quality > 0;
    }

    private static void DecreaseSellIn(Item item)
    {
        item.SellIn = item.SellIn - 1;
    }

    private static void DecreaseQuality(Item item)
    {
        if (HasQuality(item))
        {
            item.Quality = item.Quality - 1;
        }
    }

    private static void IncreaseQuality(Item item)
    {
        if (item.Quality < 50)
        {
            item.Quality = item.Quality + 1;
        }
    }
}