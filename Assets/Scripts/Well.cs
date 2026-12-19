using UnityEngine;

// ROL: INCREASES THE VALUE (degeri artiran sey) + CHILD CLASS
// "Well : GardenObject" -> Well, GardenObject'ten miras aliyor (inheritance).
// OnTriggerEnter ve GetComponent burada YOK, cunku onlar base class'ta.
// Well sadece dokununca ne olacagini soyluyor.

public class Well : GardenObject
{
    // Base class'taki ABSTRACT metodu yazmak zorundayiz.
    public override string GetDescription()
    {
        return "Kuyu (+" + waterAmount + " su)";
    }

    // OVERRIDE: base class'taki virtual Apply'i kuyuya gore degistiriyoruz.
    public override void Apply(Gardener gardener)
    {
        // IsFull: Gardener'daki hesaplanan property. Kova doluysa su ekleme.
        if (gardener.IsFull)
        {
            Debug.Log("Kova zaten dolu.");
            return;
        }

        // waterAmount base class'ta protected oldugu icin burada kullanabiliyoruz.
        // Su 8, waterAmount 4 ise 12 olmaz: Gardener.Water setter'indaki guard 10'da tutar.
        gardener.Water = gardener.Water + waterAmount;

        // base.Apply: base class'taki ortak davranisi da calistir (Console'a su miktarini yaz).
        base.Apply(gardener);
    }
}
