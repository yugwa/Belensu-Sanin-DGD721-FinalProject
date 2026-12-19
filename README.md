# Garden Grower

A small 3D Unity game about growing fruit in my home garden. The player controls a gardener (WASD / arrow keys) who carries a watering can, waters the fruit plants until they become ripe, and earns points for each ripe fruit. When the can runs out of water, the gardener must go to the well to refill it.

## Roles

- **Main character** = `Gardener` (MonoBehaviour, keyboard movement, `[SerializeField]` values set in the Inspector, start values set in `Start()`)
- **Protected value** = `Water` in the gardener's watering can (property with a guard: never below 0, never above `maxWater`; calculated properties `IsEmpty` and `IsFull`)
- **Decreases it** = `FruitPlant` (each time the gardener waters a plant, water is used) and `Mole` (steals water)
- **Increases it** = `Well` (the gardener refills the watering can here)
- **Data class** = `FruitType(name, waterNeeded, points)` (normal C# class, created with `new` in `FruitPlant.Start()`)

## Inheritance and polymorphism

- **Base class** = `GardenObject : MonoBehaviour`
  - the touch code (`OnTriggerEnter` + `GetComponent<Gardener>()`) is written only once, here
  - `protected int waterAmount` is shared with the children
  - `public virtual void Apply(Gardener gardener)` writes the gardener's water to the Console
- **Child classes** (each one overrides `Apply` and calls `base.Apply`):
  - `FruitPlant : GardenObject` uses `waterAmount` water and makes the plant grow
  - `Well : GardenObject` adds `waterAmount` water to the watering can
  - `Mole : GardenObject` steals `waterAmount` water and gives nothing back
- **Array of the base type** = `GardenObject[] gardenObjects` in `GardenManager`. When the player presses Space, a `foreach` loop calls `Apply(gardener)` on every object, and each child runs its own version.

## Controls

- `W A S D` or arrow keys: move
- Walk into a plant: water it
- Walk into the well: refill water
- Avoid the mole: it steals water
- `Space`: garden tour, every object in the garden affects the gardener once (one tour per game)

## Scripts

All scripts are in `Assets/Scripts/`.
