# Gacha Nox phone UI

Applied to `Assets/_Game/Scenes/_Game.unity`, `RightPanel.prefab`, and `PlayPanel.prefab` using the supplied `Assets/gacha nox ui` sprites.

- Phone home: Body, Face, Hair, Clothes, Hats, Presets; Home returns from choices.
- Purple character slots retain layered outfit previews and existing unlock rules.
- Studio has a purple ten-slot strip and previous/next buttons that select unlocked characters. Game close buttons use the same gradient X as Settings.
- View, Studio, Background, Settings call the existing game actions.
- Settings uses the supplied `settings/` artwork for Music/Sounds ON and OFF, its gear icon and close button. The existing SettingsMngr buttons and preference keys are retained. Reapply using `Tools > Gacha Nox > Apply Supplied Settings UI`.
- Backgrounds use all eleven PNGs from `Assets/gacha nox ui/gacha nox backgrounds`, ordered by filename. `cherry-blossom-courtyard-v2` is index 0 and the first-launch default; later launches restore the player's choice. Background sprites are stored separately from selection-card artwork.
- Body, Blush, Nose, saved outfits and per-part color restrictions retain the existing systems.

`home.png`, `clothes.png`, `face.png`, `body.png`, `colors.png`, `backgrounds.png`, `settings.png`, and `studio.png` are 1920×1080 Unity renders from an isolated validation project. The sample outfit in these previews does not change production character saves.

Validation passed for six categories, all 17 parts, clothing selection, palette/Home behavior and actual click callbacks on all four navigation buttons. This was an editor validation with isolated ad/platform dependencies, not an Android build or a full device test.

Original scene/prefab backups are in `backups/`. The optional editor menu `Tools > Gacha Nox > Apply Supplied Nox Phone UI` reapplies the theme.
