namespace AutumnYun.Systems
{
    public static class DayCycle
    {
        public static void NextDay(GameState state)
        {
            Farming.AdvanceDay(state);
            state.Day++;
            if (state.Day > Data.Data.TotalDays) state.Day = Data.Data.TotalDays;
            state.SalesToday = 0;
            SaveDB.Save(state);
        }
    }
}
