using System;
using System.Collections.Generic;
using TinyLib;
using UnityEngine;

namespace TinyT.ExampleContent
{
  /// <summary>
  /// Example plants for TinyLib.
  ///  * Glowberry: a berry bush drawn in code (no image files). A producer: pluck it for berries 3 times, then harvest.
  ///  * Maple: a tree using PNGs embedded in this DLL. Drops the game's Logs; tree taps give Maple Syrup.
  /// </summary>
  public static class ExamplePlants
  {
    private static readonly Dictionary<char, Color32> Palette = new Dictionary<char, Color32>
    {
      { 'd', TextureSources.Hex("111212") }, // outline
      { 'h', TextureSources.Hex("1a4d1d") }, // dark leaf
      { 'g', TextureSources.Hex("2d935a") }, // leaf
      { 'G', TextureSources.Hex("35c183") }, // light leaf
      { 'o', TextureSources.Hex("e07a1f") }, // berry shade
      { 'y', TextureSources.Hex("ffc93c") }, // berry
      { 'w', TextureSources.Hex("fff4c2") }, // berry shine
      { 's', TextureSources.Hex("6b4423") }, // seed dark
      { 'S', TextureSources.Hex("b07a45") }, // seed light
      { 'b', TextureSources.Hex("8a4b1f") }, // jar lid dark
      { 'B', TextureSources.Hex("b8743a") }, // jar lid light / cork
      { 'c', TextureSources.Hex("f2ecd8") }, // label / cloth
      { 'j', TextureSources.Hex("ffe08a") }, // jelly (clear, lighter than jam)
    };

    // Existing game items (Item.Id values from the game's item list).
    private const string GameLogItemId = "3d0ccbc0-1656-47dd-bb17-5c153d20dffb";        // "Log"

    /// <summary>
    /// Maple: a tree that turns red as it grows. Chop it for the game's Logs (plus saplings back),
    /// or put a tree tap on it for Maple Sap, which the cooking pot boils down into Maple Syrup.
    /// Art is in Assets/Maple (embedded in the DLL), including the sapling packet seed-bag.png.
    /// </summary>
    public static CustomPlantDefinition Maple(ContentPack pack)
    {
      return new CustomPlantDefinition
      {
        Id = "Maple",
        DisplayName = "Maple Tree",
        SeedWord = "Sapling",
        SeedDescription = "Grows a maple tree. Tap it for syrup, or chop it for logs.",
        PollenType = Manager.PollenType.Tree,
        RustleType = RustleType.Bush,

        // Stage-1..6 are complete images (trunk and shadow drawn in). The grown tree is split like
        // the game's own trees: full-top falls when chopped, full-stump stays behind it, and
        // full-shadow sits on the ground. Those three go on the same 27x53 canvas as full.png
        // so they line up.
        GrowthTextures = new[]
        {
          pack.EmbeddedTexture("Assets/Maple/Stage-1.png"),
          pack.EmbeddedTexture("Assets/Maple/Stage-2.png"),
          pack.EmbeddedTexture("Assets/Maple/Stage-3.png"),
          pack.EmbeddedTexture("Assets/Maple/Stage-4.png"),
          pack.EmbeddedTexture("Assets/Maple/Stage-5.png"),
          pack.EmbeddedTexture("Assets/Maple/Stage-6.png"),
          MapleFullPart(pack, "full-top", 0, 0),
        },
        TrunkTexture = MapleFullPart(pack, "full-stump", 5, 44),
        ShadowTexture = MapleFullPart(pack, "full-shadow", 1, 46),
        // TrunkFromStage is left at -1 (the last stage), so only the grown tree uses the separate stump and shadow.
        SeedTexture = pack.EmbeddedTexture("Assets/Maple/seed-bag.png"),

        CropItemId = GameLogItemId,
        SapItemId = "MapleSap", // the custom item below, in the same pack

        GrowthTimeInSeconds = 240f,
        WaterAmount = 2,
        CropYieldMin = 3, // logs per trunk segment
        CropYieldMax = 4,
        SeedReturnMin = 1, // saplings per trunk segment
        SeedReturnMax = 1,
        SeedValue = 12,
        SeedCost = 24,
      };
    }

    /// <summary>One layer of the grown maple, placed where it sits in full.png (27x53).</summary>
    private static Func<Texture2D> MapleFullPart(ContentPack pack, string file, int x, int y)
    {
      return TextureSources.OnCanvas(pack.EmbeddedTexture($"Assets/Maple/{file}.png"), 27, 53, x, y);
    }

    /// <summary>What a tree tap on the Maple produces. Boil two in the cooking pot for Maple Syrup.</summary>
    public static CustomItemDefinition MapleSap(ContentPack pack)
    {
      return new CustomItemDefinition
      {
        Id = "MapleSap",
        DisplayName = "Maple Sap",
        Description = "Thin, sweet sap from a maple tree. Boil it down in a cooking pot.",
        Texture = pack.EmbeddedTexture("Assets/maple-sap.png"),
        Value = 8,
      };
    }

    /// <summary>Made from Maple Sap in the cooking pot (see ExampleContentMod).</summary>
    public static CustomItemDefinition MapleSyrup(ContentPack pack)
    {
      return new CustomItemDefinition
      {
        Id = "MapleSyrup",
        DisplayName = "Maple Syrup",
        Description = "Rich syrup boiled down from maple sap.",
        Texture = pack.EmbeddedTexture("Assets/maple-syrup.png"),
        Value = 24,                 // fallback
        ValueFromIngredients = 1.5f, // (8 + 8) x 1.5 = 24, priced like the game's jams
      };
    }

    // ---- Glowberry products, following the game's own fruit chain ------------------------------
    //   Glowberry -> cooking pot (240 s) -> Glowberry Jam    (value = berry x 2.5, like the game's jams)
    //   Glowberry -> juice barrel (180 s) -> Glowberry Juice (value = berry x 2)
    //   Glowberry Juice -> cooking pot (240 s) -> Glowberry Jelly (value = juice x 2)
    // The names end in Jam/Juice/Jelly on purpose: the game shows those words as its own translated
    // label ("label.jam"...), so they read correctly in every language.
    // No descriptions: these items share the "item.glowberry" translation key with the berry.

    private static readonly Color32 GlowberryLiquid = TextureSources.Hex("ffc93c"); // colour in the pot/barrel

    public static CustomItemDefinition GlowberryJam()
    {
      return new CustomItemDefinition
      {
        Id = "GlowberryJam",
        DisplayName = "Glowberry Jam",
        Value = 30, // fallback
        ValueFromIngredients = 2.5f,
        UsableColor = GlowberryLiquid,
        Texture = TextureSources.FromAscii("GlowberryJam", Palette,
          "................",
          "................",
          "....dddddddd....",
          "...dBBBBBBBBd...",
          "...dbbbbbbbbd...",
          "....dddddddd....",
          "...dwyyyyyyyd...",
          "..dwyyoyyyoyyd..",
          "..dwycccccyoyd..",
          "..dyycccccyyyd..",
          "..dyocccccyoyd..",
          "..dyyyyoyyyyod..",
          "..doyyyyyyoyod..",
          "...dooooooood...",
          "....dddddddd....",
          "................"),
      };
    }

    public static CustomItemDefinition GlowberryJuice()
    {
      return new CustomItemDefinition
      {
        Id = "GlowberryJuice",
        DisplayName = "Glowberry Juice",
        Value = 24,
        ValueFromIngredients = 2f,
        UsableColor = GlowberryLiquid,
        Texture = TextureSources.FromAscii("GlowberryJuice", Palette,
          "................",
          ".......dd.......",
          "......dBBd......",
          "......dbbd......",
          "......dwyd......",
          "......dwyd......",
          ".....dwyyyd.....",
          "....dwyyyyyd....",
          "...dwyyyyyyod...",
          "...dwycccccod...",
          "...dyycccccod...",
          "...dyycccccod...",
          "...dyyyyyyood...",
          "...dyyyyyoood...",
          "....dddddddd....",
          "................"),
      };
    }

    public static CustomItemDefinition GlowberryJelly()
    {
      return new CustomItemDefinition
      {
        Id = "GlowberryJelly",
        DisplayName = "Glowberry Jelly",
        Value = 48,
        ValueFromIngredients = 2f,
        UsableColor = GlowberryLiquid,
        Texture = TextureSources.FromAscii("GlowberryJelly", Palette,
          "................",
          "................",
          "....dddddddd....",
          "...dccccccccd...",
          "...dccccccccd...",
          "....dooooood....",
          "...dwjjjjjjjd...",
          "..dwjjjjjjjyyd..",
          "..dwjjjjjjyyyd..",
          "..djjjjjjyyyyd..",
          "..djjjjjyyyyyd..",
          "..djjjjyyyyyod..",
          "..dyyyyyyyyood..",
          "...dooooooood...",
          "....dddddddd....",
          "................"),
      };
    }

    /// <summary>The berry the Glowberry bush drops: a standalone item, referenced by the plant's CropItemId.</summary>
    public static CustomItemDefinition GlowberryFruit()
    {
      return new CustomItemDefinition
      {
        Id = "GlowberryFruit",
        DisplayName = "Glowberry",
        Description = "A warm golden berry. (TinyT example item)",
        ItemType = InventorySlots.products,
        Value = 12,
        UsableForVinegar = true, // the useful barrel turns it into Vinegar, like the game's fruit
        UsableColor = GlowberryLiquid,
        Texture = TextureSources.FromAscii("Glowberry_Crop", Palette,
          "................",
          "................",
          "................",
          ".......dd.......",
          "......dgGd......",
          "...dddddgddd....",
          "..dwydddddwyd...",
          ".dwyyyoddwyyod..",
          ".dyyyyodyyyyod..",
          ".dyyyoodyyyood..",
          "..dooodddoood...",
          "...ddddwyoddd...",
          "......dyyyod....",
          "......dyyood....",
          ".......dddd.....",
          "................"),
      };
    }

    public static CustomPlantDefinition Glowberry()
    {
      return new CustomPlantDefinition
      {
        Id = "Glowberry",
        DisplayName = "Glowberry",
        CropItemId = "GlowberryFruit", // the item from GlowberryFruit(), in the same pack
        SeedDescription = "Grows a Glowberry bush. (TinyT example plant)",
        GrowthTimeInSeconds = 60f,
        WaterAmount = 1,
        CropYieldMin = 2, // on the final harvest
        CropYieldMax = 4,

        // A berry bush: pluck it 3 times (1 berry each, every 30 s), then the 4th pick is the
        // final harvest. After each pluck it drops back to stage 2 (the bare bush), then shows
        // berries again (stage 3). That's the default reset stage (the one before the last), so
        // ProduceResetStage isn't set.
        Producer = true,
        ProduceAmount = 3,
        ProduceTimeInSeconds = 30f,

        SeedReturnMin = 1,
        SeedReturnMax = 2,
        SeedValue = 2,
        SeedCost = 4,
        RustleType = RustleType.Bush,

        GrowthTextures = new[]
        {
          TextureSources.FromAscii("Glowberry_0", Palette,
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "......d..d......",
            ".....dGddGd.....",
            "......dggd......",
            ".......dd.......",
            "................"),

          TextureSources.FromAscii("Glowberry_1", Palette,
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            ".......dd.......",
            "......dGGd......",
            "...dd.dgGd.dd...",
            "..dGGddgddGGd...",
            "...dggdgddggd...",
            "....ddhgghdd....",
            "......dhhd......",
            "................"),

          TextureSources.FromAscii("Glowberry_2", Palette,
            "................",
            "................",
            "................",
            "................",
            "................",
            "......dddd......",
            "....ddGGGgdd....",
            "...dGGGgggggd...",
            "..dGGgggGgghd...",
            "..dGgggGGgghhd..",
            "..dggghgggghhd..",
            "...dgghhgghhd...",
            "...dhhhhhhhhd...",
            "....dddhhddd....",
            "......dhhd......",
            "................"),

          TextureSources.FromAscii("Glowberry_3", Palette,
            "................",
            "................",
            "................",
            "................",
            "................",
            "......dddd......",
            "....ddGGGgdd....",
            "...dGGdddgggd...",
            "..dGGdwyodGghd..",
            "..dGgdyyoddhhd..",
            "..dggddddwyohd..",
            "...dwyodgyyod...",
            "...dyyodhddhd...",
            "....dddhhddd....",
            "......dhhd......",
            "................"),
        },

        SeedTexture = TextureSources.FromAscii("Glowberry_Seed", Palette,
          "................",
          "................",
          "................",
          "................",
          "................",
          ".......dd.......",
          "......dSSd......",
          ".....dSSssd.....",
          "....dddSsddd....",
          "...dSSddddSSd...",
          "...dSssd.dSsd...",
          "....dsd...dsd...",
          ".....d.....d....",
          "................",
          "................",
          "................"),
      };
    }
  }
}
