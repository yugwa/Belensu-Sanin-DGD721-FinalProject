using UnityEngine;

// ROL: DECREASES THE VALUE (degeri azaltan sey) + CHILD CLASS
// "FruitPlant : GardenObject" -> FruitPlant, GardenObject'ten miras aliyor.
// Bahcivan fideye degdiginde fideyi sular:
//   - bahcivanin kovasindaki SU azalir
//   - fide buyur
//   - yeterince sulaninca meyve olgunlasir ve oyuncu puan kazanir
// OnTriggerEnter ve GetComponent burada YOK, base class'ta (GardenObject).
// Burada FruitType veri sinifindan "new" ile bir nesne olusturuyoruz.

public class FruitPlant : GardenObject, IRestartable
{
    // Inspector'dan her fide icin farkli meyve ayarlanabilir (Elma, Cilek, Portakal...)
    // Not: her sulamada harcanan su miktari "waterAmount", base class'tan geliyor.
    [SerializeField] private string fruitName = "Elma";
    [SerializeField] private int waterNeeded = 3;    // olgunlasmasi icin kac kez sulanmali
    [SerializeField] private int points = 10;        // olgunlasinca kac puan verir
    [SerializeField] private Color ripeColor = Color.red; // olgunlasinca alacagi renk

    private FruitType fruitType;   // veri sinifimizin nesnesi
    private int timesWatered;
    private bool isRipe;
    private Vector3 startScale;    // Restart icin ilk boyut
    private Color startColor;      // Restart icin ilk renk

    // Okunur property
    public bool IsRipe
    {
        get { return isRipe; }
    }

    private void Start()
    {
        // DATA CLASS NESNESI OLUSTURMA: constructor burada calisir
        fruitType = new FruitType(fruitName, waterNeeded, points);

        startScale = transform.localScale;
        startColor = GetComponent<Renderer>().material.color;
        Restart();
    }

    // INTERFACE METODU (IRestartable): fideyi sulanmamis haline dondurur.
    public void Restart()
    {
        timesWatered = 0;
        isRipe = false;
        transform.localScale = startScale;
        GetComponent<Renderer>().material.color = startColor;
    }

    // Base class'taki ABSTRACT metodu yazmak zorundayiz.
    public override string GetDescription()
    {
        return fruitType.Name + " fidesi (" + timesWatered + "/" + fruitType.WaterNeeded + ")";
    }

    // OVERRIDE: base class'taki virtual Apply'i fideye gore degistiriyoruz.
    // Fideye dokununca ne olur? -> sulanir.
    public override void Apply(Gardener gardener)
    {
        if (CanBeWatered(gardener))
        {
            // SUYU AZALT: property'nin setter'i calisir, guard 0'in altina inmesine izin vermez
            gardener.Water = gardener.Water - waterAmount;
            Grow(gardener);
            base.Apply(gardener);   // base class'taki ortak log da calissin
        }
    }

    // Fide sulanabilir mi? Olgunsa veya kovada yeterli su yoksa hayir.
    private bool CanBeWatered(Gardener gardener)
    {
        if (isRipe)
        {
            Debug.Log(fruitType.Name + " zaten olgun.");
            return false;
        }

        if (gardener.Water < waterAmount)
        {
            Debug.Log("Yeterli su yok! Once kuyudan su al.");
            return false;
        }

        return true;
    }

    // Fide her sulamada biraz buyur, yeterince sulaninca olgunlasir
    private void Grow(Gardener gardener)
    {
        timesWatered = timesWatered + 1;
        transform.localScale = transform.localScale * 1.2f;

        Debug.Log(fruitType.Name + " sulandi (" + timesWatered + "/" + fruitType.WaterNeeded + ")");

        if (timesWatered >= fruitType.WaterNeeded)
        {
            Ripen(gardener);
        }
    }

    // Meyve olgunlasir: renk degisir, oyuncu puan kazanir
    private void Ripen(Gardener gardener)
    {
        isRipe = true;
        gardener.AddScore(fruitType.Points);

        GetComponent<Renderer>().material.color = ripeColor;

        Debug.Log(fruitType.Name + " olgunlasti! +" + fruitType.Points + " puan. Toplam: " + gardener.Score);
    }
}
