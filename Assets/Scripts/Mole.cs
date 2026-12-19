using UnityEngine;

// ROL: DECREASES THE VALUE (degeri azaltan sey) + CHILD CLASS
// Bahcedeki kostebek. Bahcivan ona degince kovadan su calar.
// Fideden farki: karsiliginda hicbir sey vermez (buyume yok, puan yok).
// Dokunma kodu burada YOK, base class'ta (GardenObject).

public class Mole : GardenObject
{
    // Base class'taki ABSTRACT metodu yazmak zorundayiz.
    public override string GetDescription()
    {
        return "Kostebek (-" + waterAmount + " su)";
    }

    // OVERRIDE: base class'taki virtual Apply'i kostebege gore degistiriyoruz.
    public override void Apply(Gardener gardener)
    {
        // IsEmpty: Gardener'daki hesaplanan property. Kova bossa calacak su yok.
        if (gardener.IsEmpty)
        {
            Debug.Log("Kostebek su bulamadi, kova zaten bos.");
            return;
        }

        // Su 1, waterAmount 3 ise -2 olmaz: Gardener.Water setter'indaki guard 0'da tutar.
        gardener.Water = gardener.Water - waterAmount;
        base.Apply(gardener);
    }
}
