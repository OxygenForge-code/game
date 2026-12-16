using System.Collections.Generic;
using UnityEngine;

namespace VerdantHollow
{
    public enum ItemKind
    {
        Material,
        Food,
        Drink,
        Tool,
        Medicine,
        Quest
    }

    /// <summary>
    /// One item. Food is measured in kilocalories and drink in litres, because that is how
    /// a body actually accounts for them; ShelfLife is in game hours at 15 C.
    /// </summary>
    public class ItemDef
    {
        public string Id;
        public string Name;
        public string Note;
        public ItemKind Kind = ItemKind.Material;
        public float Weight = 0.2f;
        public int Stack = 20;
        public float Kcal;
        public float Litres;
        public float Heal;
        public float Fuel;
        public float Risk;
        public float ShelfLife;
        public Color Tint = Color.white;

        public bool Consumable { get { return Kind == ItemKind.Food || Kind == ItemKind.Drink || Kind == ItemKind.Medicine; } }
        public bool Perishes { get { return ShelfLife > 0f; } }
    }

    /// <summary>
    /// Every item in the valley. Names and notes are deliberately mundane: this is a
    /// grounded survival sim, so a chanterelle is a chanterelle and a false chanterelle
    /// will make you ill.
    /// </summary>
    public static class Items
    {
        public const string Stick = "stick";
        public const string Log = "log";
        public const string Bark = "bark";
        public const string Tinder = "tinder";
        public const string Stone = "stone";
        public const string Flint = "flint";
        public const string Cordage = "cordage";
        public const string Moss = "moss";
        public const string Bilberry = "bilberry";
        public const string Chanterelle = "chanterelle";
        public const string FalseChanterelle = "falsechanterelle";
        public const string Porcini = "porcini";
        public const string TroutRaw = "trout_raw";
        public const string TroutCooked = "trout_cooked";
        public const string TroutSmoked = "trout_smoked";
        public const string WaterRaw = "water_raw";
        public const string WaterBoiled = "water_boiled";
        public const string Poultice = "poultice";
        public const string Torch = "torch";
        public const string Spear = "spear";
        public const string Marker = "marker";

        static readonly Dictionary<string, ItemDef> map = new Dictionary<string, ItemDef>();
        public static readonly List<ItemDef> All = new List<ItemDef>();

        static Items()
        {
            Add(new ItemDef { Id = Stick, Name = "Stick", Note = "Dead branch. Fuel, or the shaft of a tool.", Weight = 0.15f, Tint = new Color(0.55f, 0.44f, 0.31f) });
            Add(new ItemDef { Id = Log, Name = "Log", Note = "Split firewood. Burns for over an hour.", Weight = 1.3f, Stack = 8, Fuel = 1.4f, Tint = new Color(0.42f, 0.33f, 0.23f) });
            Add(new ItemDef { Id = Bark, Name = "Bark strip", Note = "Inner bark. Shreds into tinder, twists into cordage.", Weight = 0.05f, Stack = 30, Tint = new Color(0.60f, 0.50f, 0.36f) });
            Add(new ItemDef { Id = Tinder, Name = "Dry tinder", Note = "Shredded bark. Catches a spark, if it is dry.", Weight = 0.02f, Stack = 30, Tint = new Color(0.78f, 0.70f, 0.50f) });
            Add(new ItemDef { Id = Stone, Name = "Stone", Note = "River-worn cobble. Builds a fire ring or a crossing.", Weight = 1.1f, Stack = 12, Tint = new Color(0.55f, 0.54f, 0.52f) });
            Add(new ItemDef { Id = Flint, Name = "Flint shard", Note = "Sharp edge. Strikes sparks on steel.", Weight = 0.1f, Stack = 10, Tint = new Color(0.35f, 0.35f, 0.38f) });
            Add(new ItemDef { Id = Cordage, Name = "Cordage", Note = "Twisted bark fibre. Binds a spear head.", Weight = 0.04f, Stack = 20, Tint = new Color(0.70f, 0.62f, 0.45f) });
            Add(new ItemDef { Id = Moss, Name = "Sphagnum moss", Note = "Clean, absorbent. Dresses a wound.", Weight = 0.05f, Stack = 20, Tint = new Color(0.40f, 0.55f, 0.28f) });

            Add(new ItemDef { Id = Bilberry, Name = "Bilberry", Note = "Vaccinium myrtillus. A handful is about 45 kcal.", Kind = ItemKind.Food, Weight = 0.02f, Stack = 40, Kcal = 45f, Litres = 0.03f, ShelfLife = 30f, Tint = new Color(0.16f, 0.18f, 0.42f) });
            Add(new ItemDef { Id = Chanterelle, Name = "Chanterelle", Note = "Cantharellus cibarius. Ridged gills, apricot smell. 45 kcal.", Kind = ItemKind.Food, Weight = 0.06f, Stack = 20, Kcal = 45f, Risk = 0.03f, ShelfLife = 18f, Tint = new Color(0.92f, 0.62f, 0.20f) });
            Add(new ItemDef { Id = FalseChanterelle, Name = "False chanterelle", Note = "Hygrophoropsis aurantiaca. Thin true gills. Emetic.", Kind = ItemKind.Food, Weight = 0.06f, Stack = 20, Kcal = 40f, Risk = 0.85f, ShelfLife = 18f, Tint = new Color(0.85f, 0.45f, 0.12f) });
            Add(new ItemDef { Id = Porcini, Name = "Porcini", Note = "Boletus edulis. Dense white flesh, no gills. 90 kcal.", Kind = ItemKind.Food, Weight = 0.12f, Stack = 20, Kcal = 90f, Risk = 0.02f, ShelfLife = 18f, Tint = new Color(0.62f, 0.47f, 0.30f) });
            Add(new ItemDef { Id = TroutRaw, Name = "Raw trout", Note = "Half a kilo of brown trout. 420 kcal, and a parasite risk.", Kind = ItemKind.Food, Weight = 0.5f, Stack = 6, Kcal = 420f, Risk = 0.45f, ShelfLife = 5f, Tint = new Color(0.55f, 0.58f, 0.50f) });
            Add(new ItemDef { Id = TroutCooked, Name = "Cooked trout", Note = "Charred over embers. 550 kcal, safe.", Kind = ItemKind.Food, Weight = 0.45f, Stack = 6, Kcal = 550f, Heal = 4f, ShelfLife = 18f, Tint = new Color(0.78f, 0.66f, 0.45f) });
            Add(new ItemDef { Id = TroutSmoked, Name = "Smoked trout", Note = "Three hours over a cool fire. 620 kcal, keeps for days.", Kind = ItemKind.Food, Weight = 0.35f, Stack = 8, Kcal = 620f, Heal = 5f, ShelfLife = 72f, Tint = new Color(0.62f, 0.42f, 0.26f) });
            Add(new ItemDef { Id = WaterRaw, Name = "Stream water", Note = "Half a litre, clear and cold. Not sterile.", Kind = ItemKind.Drink, Weight = 0.55f, Stack = 4, Litres = 0.5f, Risk = 0.32f, ShelfLife = 30f, Tint = new Color(0.35f, 0.55f, 0.60f) });
            Add(new ItemDef { Id = WaterBoiled, Name = "Boiled water", Note = "Rolling boil for a minute. Safe.", Kind = ItemKind.Drink, Weight = 0.55f, Stack = 4, Litres = 0.55f, ShelfLife = 60f, Tint = new Color(0.45f, 0.62f, 0.66f) });
            Add(new ItemDef { Id = Poultice, Name = "Moss poultice", Note = "Moss bound in cordage. Draws out the sickness.", Kind = ItemKind.Medicine, Weight = 0.08f, Stack = 6, Heal = 12f, ShelfLife = 120f, Tint = new Color(0.45f, 0.60f, 0.32f) });

            Add(new ItemDef { Id = Torch, Name = "Torch", Note = "Resin-rich head on a stick. About an hour of light.", Kind = ItemKind.Tool, Weight = 0.5f, Stack = 1, Tint = new Color(0.85f, 0.55f, 0.25f) });
            Add(new ItemDef { Id = Spear, Name = "Fishing spear", Note = "Flint point, cord-bound. For the river.", Kind = ItemKind.Tool, Weight = 1.0f, Stack = 1, Tint = new Color(0.60f, 0.55f, 0.45f) });
            Add(new ItemDef { Id = Marker, Name = "Warden's marker", Note = "A carved board. It belongs on the north cairn.", Kind = ItemKind.Quest, Weight = 0.6f, Stack = 1, Tint = new Color(0.72f, 0.62f, 0.42f) });
        }

        static void Add(ItemDef d)
        {
            map[d.Id] = d;
            All.Add(d);
        }

        public static ItemDef Get(string id)
        {
            ItemDef d;
            return map.TryGetValue(id, out d) ? d : null;
        }

        public static string NameOf(string id)
        {
            ItemDef d = Get(id);
            return d != null ? d.Name : id;
        }
    }

    public class Recipe
    {
        public string Result;
        public int Count = 1;
        public string[] Need;
        public int[] Amount;

        public Recipe(string result, int count, string[] need, int[] amount)
        {
            Result = result; Count = count; Need = need; Amount = amount;
        }
    }

    public static class Recipes
    {
        public static readonly List<Recipe> All = new List<Recipe>
        {
            new Recipe(Items.Tinder, 2, new[] { Items.Bark }, new[] { 1 }),
            new Recipe(Items.Cordage, 1, new[] { Items.Bark }, new[] { 2 }),
            new Recipe(Items.Torch, 1, new[] { Items.Stick, Items.Bark, Items.Tinder }, new[] { 1, 1, 1 }),
            new Recipe(Items.Spear, 1, new[] { Items.Stick, Items.Flint, Items.Cordage }, new[] { 1, 1, 1 }),
            new Recipe(Items.Poultice, 1, new[] { Items.Moss, Items.Cordage }, new[] { 2, 1 })
        };
    }
}
