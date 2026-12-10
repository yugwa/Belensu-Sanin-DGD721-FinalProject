using UnityEngine;

// ROL: DECREASES THE VALUE (degeri azaltan sey)
// Bahcedeki bir meyve fidesi. Bahcivan fideye degdiginde fideyi sular:
//   - bahcivanin kovasindaki SU azalir
//   - fide buyur
//   - yeterince sulaninca meyve olgunlasir ve oyuncu puan kazanir
// Burada FruitType veri sinifindan "new" ile bir nesne olusturuyoruz.

public class FruitPlant : MonoBehaviour
{
    // Inspector'dan her fide icin farkli meyve ayarlanabilir (Elma, Cilek, Portakal...)
    [SerializeField] private string fruitName = "Elma";
    [SerializeField] private int waterNeeded = 3;    // olgunlasmasi icin kac kez sulanmali
    [SerializeField] private int points = 10;        // olgunlasinca kac puan verir
    [SerializeField] private int waterCost = 2;      // her sulamada kovadan ne kadar su gider
    [SerializeField] private Color ripeColor = Color.red; // olgunlasinca alacagi renk

    private FruitType fruitType;   // veri sinifimizin nesnesi
    private int timesWatered;
    private bool isRipe;

    // Hesaplanan/okunur property
    public bool IsRipe
    {
        get { return isRipe; }
    }

    private void Start()
    {
        // DATA CLASS NESNESI OLUSTURMA: constructor burada calisir
        fruitType = new FruitType(fruitName, waterNeeded, points);

        timesWatered = 0;
        isRipe = false;
    }

    // Baska bir collider bu nesnenin trigger alanina girdiginde Unity bu metodu cagirir.
    private void OnTriggerEnter(Collider other)
    {
        // Degen nesne bahcivan mi? Degilse (null) hicbir sey yapma.
        Gardener gardener = other.GetComponent<Gardener>();
        if (gardener == null)
        {
            return;
        }

        if (isRipe)
        {
            Debug.Log(fruitType.Name + " zaten olgun.");
            return;
        }

        if (gardener.Water < waterCost)
        {
            Debug.Log("Yeterli su yok! Once kuyudan su al.");
            return;
        }

        // SUYU AZALT: property'nin setter'i calisir, guard 0'in altina inmesine izin vermez
        gardener.Water = gardener.Water - waterCost;
        timesWatered = timesWatered + 1;

        // Fide her sulamada biraz buyusun
        transform.localScale = transform.localScale * 1.2f;

        Debug.Log(fruitType.Name + " sulandi (" + timesWatered + "/" + fruitType.WaterNeeded + "). Kalan su: " + gardener.Water);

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

        Renderer plantRenderer = GetComponent<Renderer>();
        if (plantRenderer != null)
        {
            plantRenderer.material.color = ripeColor;
        }

        Debug.Log(fruitType.Name + " olgunlasti! +" + fruitType.Points + " puan. Toplam: " + gardener.Score);
    }
}
