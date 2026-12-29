namespace AutumnYun.Systems
{
    public static class Economy
    {
        public static bool SellRaw(GameState state, string itemId)
        {
            if (!state.RemoveItem(itemId, 1)) return false;
            if (Data.Recipes.RawSellPrice.TryGetValue(itemId, out int price))
            {
                state.Money += price;
                return true;
            }
            return false;
        }
    }
}
