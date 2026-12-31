using System.Collections.Generic;
using System.Linq;
using MelonLoader;
using TinyLib;
using UnityEngine;

namespace TinyT.ExampleContent
{
  /// <summary>
  /// Example content mod: shows how another mod adds items, plants and recipes through TinyLib.
  /// Needs TinyLib.dll in the Mods folder.
  /// </summary>
  public class ExampleContentMod : MelonMod
  {
    public override void OnInitializeMelon()
    {
      // The pack id prefixes every save name, e.g. the Glowberry seed is "tinytexample.glowberry.seed".
      // Keep it stable once people have saves using this content.
      var pack = Content.CreatePack("TinyTExample");

      // While developing, read the PNGs straight from this project's folder instead of the copies
      // embedded in the DLL: save a PNG, and Settings > Reload Textures (or Auto), or /reload, shows it in game.
      // Empty in Release builds, and ignored if the folder doesn't exist, so it's safe to ship.
      pack.SourceFolder = DevPaths.ProjectDir;

      pack.AddItem(ExamplePlants.GlowberryFruit()); // standalone item, dropped by the Glowberry plant
      pack.AddPlant(ExamplePlants.Glowberry());
      pack.AddToShop("Glowberry.seed");

      // Glowberry products: jam and jelly (via juice), the same chain as the game's fruit.
      pack.AddItem(ExamplePlants.GlowberryJam());
      pack.AddItem(ExamplePlants.GlowberryJuice());
      pack.AddItem(ExamplePlants.GlowberryJelly());
      pack.AddRecipe(new CustomRecipeDefinition
      {
        OutputItemId = "GlowberryJam", Ingredients = new[] { "GlowberryFruit" },
        Station = SpecialBuildingType.CookingPot, ProductionTimeInSeconds = 240f,
      });
      pack.AddRecipe(new CustomRecipeDefinition
      {
        OutputItemId = "GlowberryJuice", Ingredients = new[] { "GlowberryFruit" },
        Station = SpecialBuildingType.Keg, ProductionTimeInSeconds = 180f, // Keg = the juice barrel
      });
      pack.AddRecipe(new CustomRecipeDefinition
      {
        OutputItemId = "GlowberryJelly", Ingredients = new[] { "GlowberryJuice" },
        Station = SpecialBuildingType.CookingPot, ProductionTimeInSeconds = 240f,
      });

      Guide.Register(); // pages for players in TinyLib's Guide Book

      // Changing the game's own content works the same way, e.g.:
      //   pack.ModifyItem("Wheat", item => item.value = 20); // Wheat Flour etc. re-price from it
      //   pack.ModifyPlant("p_Carrot", plant => plant.growthTimeInSeconds = 30);
      // The jam tart made from Glowberry Jam is in JsonPack/pack.json, as an example of a JSON pack.

      // The Maple tree, its syrup, the Sap Evaporator and the Sap Collector moved to TinyExtras
      // (TinyExtras/Maple/Maple.cs), which shows machines with their own art, menu labels and class.
    }
  }
}
