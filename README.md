# Geometry Clash

Mobile lane battler prototype: build a deck, spend ink to send units down three lanes and break the opponent's walls.

<!-- Need to add gif or screen -->
<p align="center"><img src="Visuals/Gameplay.gif" width="392" alt="Geometry Clash gameplay: placing units, then sending them down a lane"></p>

Team project made in Unity at Rubika, October 2024 to January 2025.

## Team

- **Lola-Jeanne Lefebvre (Lola-JLFB):** AI design, game design, UI design and vision owner
- **Nicolas Burns Garrido (Nicolas-Burns-Garrido):** AI balancing, game balancing and game design
- **Pierre-Antoine Chalaron (PierreAC29):** AI balancing, economy design and game design
- **Eliot Denue (Unielde):** AI design, game design and UI design
- **Pix Farin (IdkHowButHereIAm):** gameplay programming, tool programming, UI desing and UI programming (grid, units, deck, card collection, shop and menus)
- **Enzo Dufour:** AI programming, gampelay programming and tool programming (opponent AI and its design tools, lane effects, ink system and first version of the menus)

## Opponent AI, lane effects and ink (Enzo Dufour)

- **Opponent AI:** [AIManager](Assets/Scripts/Managers/AIManager.cs) scores the three lanes from the health of the walls, the units on both sides, their distance to the walls and who holds the lane effect. It picks the best lane, draws a unit pattern from its deck, then waits until it has enough ink to deploy each unit. It follows the same ink and unit limits as the player and takes a random time to decide.
- **Opponents made by designers:** an opponent is a set of assets edited in the Inspector without touching the code.
  - [AIProfileData](Assets/Scripts/ScriptableObjects/AIProfileData.cs) holds the behaviour (balanced, offensive or defensive) and ten score values, each explained by a tooltip.
  - [DeckData](Assets/Scripts/ScriptableObjects/DeckData.cs) holds the unit patterns: the units, the cell of each one and the lane score that calls for this pattern.
  - [ChooseAiProfile](Assets/Scripts/ScriptableObjects/ChooseAiProfile.cs) is a weighted table that draws the opponent of each match.
  - The score of each lane is visible in the Inspector during play. The team went from three opponents to nine with these assets.
- **Lane effects:** [EffectManager](Assets/Scripts/Managers/EffectManager.cs) gives each lane a random effect and reveals them one by one during the match. [Line](Assets/Scripts/Line/Line.cs) gives the effect to the side with the most units in the lane and shows who holds it. Each effect is a ScriptableObject behind a shared [interface](Assets/Scripts/Interface/IEffect.cs). Seven were written and three are in the game: [ink production](Assets/Scripts/Effects/Test/BoostInkProductionEffect.cs), [unit cost reduction](Assets/Scripts/Effects/Test/UnitCostReductionEffect.cs) and [damage to the opposing wall](Assets/Scripts/Effects/Test/WallLostHpEffect.cs).
- **Ink:** [InkManager](Assets/Scripts/Managers/InkManager.cs) produces the resource that both sides spend to deploy units.
- **Interface:** the first version of the menu scene, with its Play, Collection, Shop, Rank and Profile pages and their tab bar. In the match, the [ink gauge](Assets/Scripts/UI/InkUI.cs), the [timer before the next effect](Assets/Scripts/UI/EffectUI.cs) and the lane banners.
- **Grid:** in the team's [GridManager](Assets/Scripts/Managers/GridManager.cs), the placement of the AI's units and the queries used by both the AI and the effects.

## Open the project

Unity 2022.3.46f1, scene `Assets/Scenes/MenuNavigation`.

Third-party package: DOTween.
