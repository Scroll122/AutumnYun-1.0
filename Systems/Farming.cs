namespace AutumnYun.Systems
{
    public static class Farming
    {
        public static void AdvanceDay(GameState state)
        {
            var keys = new System.Collections.Generic.List<string>(state.Crops.Keys);
            foreach (var k in keys)
            {
                state.Crops[k]++;
                int need = Data.Recipes.CropGrowDays.ContainsKey(k) ? Data.Recipes.CropGrowDays[k] : 2;
                if (state.Crops[k] >= need)
                {
                    state.AddItem(k, 1);
                    state.Crops[k] = 0;
                }
            }
        }
    }
}
