# Garden Grower

A small 3D Unity game about growing fruit in my home garden. The player controls a gardener who carries a watering can, waters the fruit plants until they become ripe, and earns points for each ripe fruit. The well refills the can, the mole steals water. The game is won when all fruits are ripe.

**How to run:** open the project with Unity 6000.3.10f1, open `Assets/Scenes/Garden.unity` and press Play.

## Controls

- `W A S D` or arrow keys: move
- Walk into a plant: water it (leave and come back to water it again)
- Walk into the well: refill water
- Avoid the mole: it steals water
- `Space`: garden tour, every object in the garden affects the gardener once (one tour per game)
- `R`: restart the game

## Roles

- **Main character** = `Gardener`
- **Protected value** = `Water` in the gardener's watering can
- **Decreases it** = `FruitPlant` (watering uses water) and `Mole` (steals water)
- **Increases it** = `Well`
- **Data class** = `FruitType`

## OOP MAP

All files are in `Assets/Scripts/`.

| # | Checklist item | File and class | Where exactly | Concept |
|---|---|---|---|---|
| 1 | All fields private / protected | all classes | `[SerializeField] private` fields, `protected int waterAmount` in `GardenObject` | Encapsulation |
| 1 | Guarded property 1 | `Gardener.cs`, `Gardener` | `Water`: never below 0, never above `maxWater` | Encapsulation, property |
| 1 | Guarded property 2 | `Gardener.cs`, `Gardener` | `Score`: never below 0, `private set` | Encapsulation, property |
| 2 | Normal C# class with a constructor | `FruitType.cs`, `FruitType` | `FruitType(string name, int waterNeeded, int points)`, created with `new` in `FruitPlant.Start()` | Class, object, constructor |
| 3 | Base class | `GardenObject.cs`, `GardenObject` | shared touch code in `OnTriggerEnter` | Inheritance |
| 3 | 3 child classes | `FruitPlant.cs`, `Well.cs`, `Mole.cs` | `class Well : GardenObject` | Inheritance |
| 4 | Virtual / override method | `GardenObject.cs` and the 3 children | `virtual Apply(Gardener)`, overridden by each child, which also calls `base.Apply` | Method overriding |
| 4 | Called through an array of the base type | `GardenManager.cs`, `GardenManager` | `GardenObject[] gardenObjects`, `foreach` loop in `StartTour()` | Polymorphism |
| 5 | Abstract base class and abstract method | `GardenObject.cs`, `GardenObject` | `abstract class GardenObject`, `abstract string GetDescription()` | Abstraction |
| 5 | Interface used in 2 classes | `IRestartable.cs`, `IRestartable` | implemented by `Gardener` and `FruitPlant`, called in `GardenManager.RestartGame()` | Interface |
| 6 | At least 6 own classes | 7 classes + 1 interface | `Gardener`, `FruitType`, `GardenObject`, `FruitPlant`, `Well`, `Mole`, `GardenManager`, `IRestartable` | Each class has one job |

Other concepts used: calculated properties (`IsEmpty` and `IsFull` in `Gardener`, `IsWon` in `GardenManager`).
