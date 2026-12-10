# Garden Grower

A small 3D Unity game about growing fruit in my home garden. The player controls a gardener (WASD / arrow keys) who carries a watering can, waters the fruit plants until they become ripe, and earns points for each ripe fruit. When the can runs out of water, the gardener must go to the well to refill it.

## Roles

- **Main character** = `Gardener` (MonoBehaviour, keyboard movement, `[SerializeField]` values set in the Inspector, start values set in `Start()`)
- **Protected value** = `Water` in the gardener's watering can (property with a guard: never below 0, never above `maxWater`; calculated properties `IsEmpty` and `IsFull`)
- **Decreases it** = `FruitPlant` (each time the gardener waters a plant, water is used)
- **Increases it** = `Well` (the gardener refills the watering can here)
- **Data class** = `FruitType(name, waterNeeded, points)` (normal C# class, created with `new` in `FruitPlant.Start()`)

## Controls

- `W A S D` or arrow keys: move
- Walk into a plant: water it
- Walk into the well: refill water

## Scripts

All scripts are in `Assets/Scripts/`.
