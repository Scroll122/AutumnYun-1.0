using System.Collections.Generic;

namespace AutumnYun.Data
{
    public static class Data
    {
        public const int ScreenW = 1280;
        public const int ScreenH = 720;
        public const int TotalDays = 28;

        public static readonly Dictionary<string, string> ItemNames = new Dictionary<string, string>
        {
            {"juniper_berry", "Ягоды можжевельника"},
            {"matcha_leaf", "Листья матчи"},
            {"hozicha_leaf", "Листья ходзичи"},
            {"yuzu_fruit", "Плоды юдзу"},
            {"mint_leaf", "Листья мяты"},
            {"copper_ore", "Медная руда"},
            {"iron_ore", "Железная руда"},
            {"juniper_tea", "Можжевеловый чай"},
            {"matcha_latte", "Матча-латте"},
            {"hozicha", "Ходзи-чай"},
            {"yuzu_lemonade", "Юдзу-лимонад"},
            {"juniper_tincture", "Можжевеловая настойка"},
            {"herbal_tincture", "Травяная настойка"}
        };
    }
}
