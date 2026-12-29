using System.Collections.Generic;

namespace AutumnYun
{
    public class GameState
    {
        public int Day = 1;
        public int Money = 500;
        public int CityTrust = 10;
        public float PlayerX = 640f;
        public float PlayerY = 360f;
        public float TimeOfDay = 8f;
        public Dictionary<string, int> Inventory = new Dictionary<string, int>();
        public Dictionary<string, int> NpcTrust = new Dictionary<string, int>();
        public Dictionary<string, int> Crops = new Dictionary<string, int>();
        public Dictionary<string, int> TinctureAge = new Dictionary<string, int>();
        public int CafeLevel = 1;
        public int SalesToday = 0;
        public bool FairOpen = false;

        public void AddItem(string id, int count)
        {
            if (!Inventory.ContainsKey(id)) Inventory[id] = 0;
            Inventory[id] += count;
        }

        public bool RemoveItem(string id, int count)
        {
            if (!Inventory.ContainsKey(id) || Inventory[id] < count) return false;
            Inventory[id] -= count;
            return true;
        }

        public int GetTrust(string npcId)
        {
            if (!NpcTrust.ContainsKey(npcId)) NpcTrust[npcId] = 10;
            return NpcTrust[npcId];
        }

        public void AddTrust(string npcId, int delta)
        {
            int cur = GetTrust(npcId);
            NpcTrust[npcId] = System.Math.Clamp(cur + delta, 0, 100);
            CityTrust = System.Math.Clamp(CityTrust + (delta > 0 ? 1 : -1), 0, 100);
        }
    }
}
