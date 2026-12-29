using System.Collections.Generic;

namespace AutumnYun.Data
{
    public class RecipeInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Ingredient1 { get; set; }
        public int Count1 { get; set; }
        public int Price { get; set; }
        public int TrustBonus { get; set; }
        public bool IsTincture { get; set; }
    }

    public static class Recipes
    {
        public static readonly List<RecipeInfo> Drinks = new List<RecipeInfo>
        {
            new RecipeInfo { Id="juniper_tea", Name="Можжевеловый чай", Ingredient1="juniper_berry", Count1=1, Price=45, TrustBonus=3, IsTincture=false },
            new RecipeInfo { Id="matcha_latte", Name="Матча-латте", Ingredient1="matcha_leaf", Count1=1, Price=60, TrustBonus=4, IsTincture=false },
            new RecipeInfo { Id="hozicha", Name="Ходзи-чай", Ingredient1="hozicha_leaf", Count1=1, Price=50, TrustBonus=3, IsTincture=false },
            new RecipeInfo { Id="yuzu_lemonade", Name="Юдзу-лимонад", Ingredient1="yuzu_fruit", Count1=1, Price=65, TrustBonus=4, IsTincture=false },
            new RecipeInfo { Id="juniper_tincture", Name="Можжевеловая настойка", Ingredient1="juniper_berry", Count1=2, Price=120, TrustBonus=7, IsTincture=true },
            new RecipeInfo { Id="herbal_tincture", Name="Травяная настойка", Ingredient1="mint_leaf", Count1=2, Price=95, TrustBonus=6, IsTincture=true }
        };

        public static readonly Dictionary<string, int> CropGrowDays = new Dictionary<string, int>
        {
            {"juniper_berry", 2},
            {"matcha_leaf", 2},
            {"hozicha_leaf", 3},
            {"yuzu_fruit", 3},
            {"mint_leaf", 1}
        };

        public static readonly Dictionary<string, int> RawSellPrice = new Dictionary<string, int>
        {
            {"juniper_berry", 15},
            {"matcha_leaf", 20},
            {"hozicha_leaf", 18},
            {"yuzu_fruit", 22},
            {"mint_leaf", 10},
            {"copper_ore", 25},
            {"iron_ore", 40}
        };
    }
}
