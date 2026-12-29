using System.Collections.Generic;

namespace AutumnYun.Data
{
    public class FamilyInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int HouseX { get; set; }
        public int HouseY { get; set; }
        public List<string> NpcIds { get; set; } = new List<string>();
    }

    public static class Families
    {
        public static readonly List<FamilyInfo> All = new List<FamilyInfo>
        {
            new FamilyInfo { Id = 1, Name = "Семья Лилии", HouseX = 180, HouseY = 180, NpcIds = new List<string>{"npc_01","npc_02","npc_03"} },
            new FamilyInfo { Id = 2, Name = "Смотрители маяка", HouseX = 420, HouseY = 160, NpcIds = new List<string>{"npc_04","npc_05","npc_06"} },
            new FamilyInfo { Id = 3, Name = "У мельника", HouseX = 660, HouseY = 150, NpcIds = new List<string>{"npc_07","npc_08","npc_09"} },
            new FamilyInfo { Id = 4, Name = "Бин-Бин", HouseX = 900, HouseY = 170, NpcIds = new List<string>{"npc_10","npc_11","npc_12"} },
            new FamilyInfo { Id = 5, Name = "Семья пекаря", HouseX = 1100, HouseY = 190, NpcIds = new List<string>{"npc_13","npc_14","npc_15"} },
            new FamilyInfo { Id = 6, Name = "Семья кузнеца", HouseX = 160, HouseY = 430, NpcIds = new List<string>{"npc_16","npc_17","npc_18"} },
            new FamilyInfo { Id = 7, Name = "Почта и радио", HouseX = 390, HouseY = 410, NpcIds = new List<string>{"npc_19","npc_20","npc_21"} },
            new FamilyInfo { Id = 8, Name = "Семья школы", HouseX = 620, HouseY = 450, NpcIds = new List<string>{"npc_22","npc_23","npc_24"} },
            new FamilyInfo { Id = 9, Name = "Семья рыбаков", HouseX = 860, HouseY = 420, NpcIds = new List<string>{"npc_25","npc_26","npc_27"} },
            new FamilyInfo { Id = 10, Name = "Семья больницы", HouseX = 1090, HouseY = 440, NpcIds = new List<string>{"npc_28","npc_29","npc_30"} },
            new FamilyInfo { Id = 11, Name = "Сельский вестник", HouseX = 200, HouseY = 590, NpcIds = new List<string>{"npc_31","npc_32","npc_33"} },
            new FamilyInfo { Id = 12, Name = "Семья фермеров", HouseX = 440, HouseY = 600, NpcIds = new List<string>{"npc_34","npc_35","npc_36"} },
            new FamilyInfo { Id = 13, Name = "Семья мастеров", HouseX = 680, HouseY = 610, NpcIds = new List<string>{"npc_37","npc_38","npc_39"} },
            new FamilyInfo { Id = 14, Name = "Старожилы", HouseX = 920, HouseY = 590, NpcIds = new List<string>{"npc_40","npc_41","npc_42"} },
            new FamilyInfo { Id = 15, Name = "Травники", HouseX = 1140, HouseY = 610, NpcIds = new List<string>{"npc_43","npc_44","npc_45"} }
        };
    }
}
