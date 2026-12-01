> [!CAUTION]
> **This project uses AI! You can read more about it [HERE](https://github.com/Epic-Oreo/TinyLib/blob/main/AI_DISCLOSURE.md)**
# TinyT.ExampleContent

An example content mod for **Tiny Terraces** using [TinyLib](https://github.com/Epic-Oreo/TinyLib). Needs `TinyLib.dll` in the game's `Mods` folder.

- **Glowberry**: a producer bush drawn in code, with jam, juice and jelly recipes; the fruit also makes vinegar.
- **Maple tree**: hand-drawn sprites (`Assets/Maple`), drops the game's logs; a tree tap gives Maple Sap, which the cooking pot turns into Maple Syrup.
- **JSON pack** (`JsonPack/pack.json`): a Glowberry Jam Tart, copied to `UserData/TinyLib/Packs/TinyTJsonExample` on build.

Debug builds read the PNGs straight from `Assets/` (`pack.SourceFolder`) so edits show up with TinyLib's texture reload.

## Building
Clone next to TinyLib (`../TinyLib`) to build both together; otherwise it references `TinyLib.dll` from the game's `Mods` folder. Game paths are in `TinyT.Shared.props`.
