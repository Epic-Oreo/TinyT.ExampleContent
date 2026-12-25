using TinyLib.UI;

namespace TinyT.ExampleContent
{
  /// <summary>Example: pages in TinyLib's Guide Book, telling players how to use what the mod adds.</summary>
  internal static class Guide
  {
    private const string Mod = "Example Content";

    public static void Register()
    {
      TinyUI.AddGuidePage(Mod, "Glowberries",
        "A golden berry bush. It grows in 1 minute, then gives a berry every 30 seconds. After 3 berries, the next harvest takes the whole bush and gives 2 to 4 berries and some seeds.\n\n" +
        "WHAT TO MAKE\n" +
        "- Glowberry Jam: 1 berry in the cooking pot\n" +
        "- Glowberry Juice: 1 berry in the juice barrel\n" +
        "- Glowberry Jelly: 1 juice in the cooking pot\n" +
        "- Glowberry Jam Tart: wheat flour and jam in the oven\n" +
        "- Vinegar: berries in the useful barrel\n\n" +
        "The shop sells glowberry seeds only after you have owned one. For now, your first has to come from a cheat, such as TinyUtility's Add Item window.");

      TinyUI.AddGuidePage(Mod, "Doctor Pep",
        "1 bell pepper in the juice barrel makes a Doctor Pep in 30 seconds. It sells for 300 gold.\n\n" +
        "It's part of the example JSON pack, which adds items without any code.");
    }
  }
}
