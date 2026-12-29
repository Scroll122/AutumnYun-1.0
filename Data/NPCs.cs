using System.Collections.Generic;

namespace AutumnYun.Data
{
    public class NpcInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int FamilyId { get; set; }
        public string FavDrink { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
    }

    public static class NpcDatabase
    {
        public static readonly List<NpcInfo> All = new List<NpcInfo>
        {
            new NpcInfo { Id="npc_01", Name="Мама", FamilyId=1, FavDrink="juniper_tincture", X=220, Y=260 },
            new NpcInfo { Id="npc_02", Name="Папа", FamilyId=1, FavDrink="juniper_tea", X=260, Y=280 },
            new NpcInfo { Id="npc_03", Name="Брат Миша", FamilyId=1, FavDrink="matcha_latte", X=300, Y=250 },
            new NpcInfo { Id="npc_04", Name="Ая", FamilyId=2, FavDrink="matcha_latte", X=460, Y=240 },
            new NpcInfo { Id="npc_05", Name="Дед Егор", FamilyId=2, FavDrink="juniper_tea", X=500, Y=250 },
            new NpcInfo { Id="npc_06", Name="Тётя Вера", FamilyId=2, FavDrink="hozicha", X=540, Y=230 },
            new NpcInfo { Id="npc_07", Name="Мельник Борис", FamilyId=3, FavDrink="juniper_tea", X=700, Y=230 },
            new NpcInfo { Id="npc_08", Name="Марфа", FamilyId=3, FavDrink="herbal_tincture", X=740, Y=240 },
            new NpcInfo { Id="npc_09", Name="Старый Жернов", FamilyId=3, FavDrink="hozicha", X=780, Y=220 },
            new NpcInfo { Id="npc_10", Name="Марк", FamilyId=4, FavDrink="matcha_latte", X=940, Y=240 },
            new NpcInfo { Id="npc_11", Name="Стелла", FamilyId=4, FavDrink="yuzu_lemonade", X=980, Y=250 },
            new NpcInfo { Id="npc_12", Name="Курьер Дима", FamilyId=4, FavDrink="juniper_tea", X=1020, Y=230 },
            new NpcInfo { Id="npc_13", Name="Пекарь Коля", FamilyId=5, FavDrink="matcha_latte", X=1140, Y=250 },
            new NpcInfo { Id="npc_14", Name="Тётя Зина", FamilyId=5, FavDrink="hozicha", X=1180, Y=260 },
            new NpcInfo { Id="npc_15", Name="Соня", FamilyId=5, FavDrink="juniper_tea", X=1220, Y=240 },
            new NpcInfo { Id="npc_16", Name="Кузнец Гриша", FamilyId=6, FavDrink="herbal_tincture", X=200, Y=490 },
            new NpcInfo { Id="npc_17", Name="Клава", FamilyId=6, FavDrink="juniper_tea", X=240, Y=500 },
            new NpcInfo { Id="npc_18", Name="Ваня", FamilyId=6, FavDrink="matcha_latte", X=280, Y=480 },
            new NpcInfo { Id="npc_19", Name="Почтальон Семён", FamilyId=7, FavDrink="juniper_tea", X=430, Y=470 },
            new NpcInfo { Id="npc_20", Name="Радист Оля", FamilyId=7, FavDrink="hozicha", X=470, Y=480 },
            new NpcInfo { Id="npc_21", Name="Малыш Тима", FamilyId=7, FavDrink="matcha_latte", X=510, Y=460 },
            new NpcInfo { Id="npc_22", Name="Учительница Анна", FamilyId=8, FavDrink="hozicha", X=660, Y=510 },
            new NpcInfo { Id="npc_23", Name="Директор Павел", FamilyId=8, FavDrink="juniper_tea", X=700, Y=520 },
            new NpcInfo { Id="npc_24", Name="Библиотекарь Нина", FamilyId=8, FavDrink="juniper_tincture", X=740, Y=500 },
            new NpcInfo { Id="npc_25", Name="Рыбак Степан", FamilyId=9, FavDrink="juniper_tincture", X=900, Y=480 },
            new NpcInfo { Id="npc_26", Name="Баба Нюра", FamilyId=9, FavDrink="hozicha", X=940, Y=490 },
            new NpcInfo { Id="npc_27", Name="Костя", FamilyId=9, FavDrink="yuzu_lemonade", X=980, Y=470 },
            new NpcInfo { Id="npc_28", Name="Врач Елена", FamilyId=10, FavDrink="herbal_tincture", X=1130, Y=500 },
            new NpcInfo { Id="npc_29", Name="Санитар Петрович", FamilyId=10, FavDrink="juniper_tea", X=1170, Y=510 },
            new NpcInfo { Id="npc_30", Name="Медсестра Катя", FamilyId=10, FavDrink="matcha_latte", X=1210, Y=490 },
            new NpcInfo { Id="npc_31", Name="Журналист Артём", FamilyId=11, FavDrink="juniper_tea", X=240, Y=650 },
            new NpcInfo { Id="npc_32", Name="Фотограф Лиза", FamilyId=11, FavDrink="yuzu_lemonade", X=280, Y=660 },
            new NpcInfo { Id="npc_33", Name="Редактор Валерий", FamilyId=11, FavDrink="hozicha", X=320, Y=640 },
            new NpcInfo { Id="npc_34", Name="Фермер Фёдор", FamilyId=12, FavDrink="juniper_tea", X=480, Y=660 },
            new NpcInfo { Id="npc_35", Name="Доярка Люся", FamilyId=12, FavDrink="matcha_latte", X=520, Y=670 },
            new NpcInfo { Id="npc_36", Name="Пастух Тихон", FamilyId=12, FavDrink="herbal_tincture", X=560, Y=650 },
            new NpcInfo { Id="npc_37", Name="Часовщик Лев", FamilyId=13, FavDrink="hozicha", X=720, Y=670 },
            new NpcInfo { Id="npc_38", Name="Плотник Слава", FamilyId=13, FavDrink="juniper_tea", X=760, Y=680 },
            new NpcInfo { Id="npc_39", Name="Портной Зоя", FamilyId=13, FavDrink="matcha_latte", X=800, Y=660 },
            new NpcInfo { Id="npc_40", Name="Сторож дед Матвей", FamilyId=14, FavDrink="juniper_tincture", X=960, Y=650 },
            new NpcInfo { Id="npc_41", Name="Бабушка Дуся", FamilyId=14, FavDrink="hozicha", X=1000, Y=660 },
            new NpcInfo { Id="npc_42", Name="Гармонист Иван", FamilyId=14, FavDrink="juniper_tincture", X=1040, Y=640 },
            new NpcInfo { Id="npc_43", Name="Травница Агафья", FamilyId=15, FavDrink="herbal_tincture", X=1180, Y=670 },
            new NpcInfo { Id="npc_44", Name="Аптекарь Юрий", FamilyId=15, FavDrink="juniper_tincture", X=1220, Y=680 },
            new NpcInfo { Id="npc_45", Name="Собирательница Леся", FamilyId=15, FavDrink="yuzu_lemonade", X=1260, Y=660 }
        };
    }
}
