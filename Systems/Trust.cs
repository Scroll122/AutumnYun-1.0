namespace AutumnYun.Systems
{
    public static class Trust
    {
        public static void OnDrinkSold(GameState state, string npcId, string drinkId, int baseBonus)
        {
            int bonus = baseBonus;
            foreach (var n in Data.NpcDatabase.All)
            {
                if (n.Id == npcId && n.FavDrink == drinkId)
                    bonus += 5;
            }
            state.AddTrust(npcId, bonus);
        }
    }
}
