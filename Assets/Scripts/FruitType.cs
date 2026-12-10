// ROL: DATA CLASS (veri sinifi)
// Bu NORMAL bir C# sinifidir, MonoBehaviour DEGILDIR.
// Bu yuzden:
//   - Bir GameObject'e surukleyip eklenemez.
//   - "new FruitType(...)" ile kodun icinde nesnesi olusturulur.
//   - Constructor (yapici metot) kullanabilir.
// Gorevi: bir meyve turunun bilgilerini bir arada tutmak.

public class FruitType
{
    // PRIVATE FIELD'lar: disaridan dogrudan erisilemez (encapsulation / kapsulleme).
    private string name;
    private int waterNeeded;   // meyvenin olgunlasmasi icin kac kez sulanmasi gerekiyor
    private int points;        // olgunlasinca oyuncuya kac puan veriyor

    // PROPERTY'ler: sadece "get" var, "set" yok.
    // Yani disaridan okunabilir ama degistirilemez (read-only).
    public string Name
    {
        get { return name; }
    }

    public int WaterNeeded
    {
        get { return waterNeeded; }
    }

    public int Points
    {
        get { return points; }
    }

    // CONSTRUCTOR (parametreli yapici metot)
    // "new FruitType("Elma", 3, 10)" yazildiginda bu metot calisir
    // ve private field'lara ilk degerlerini verir.
    public FruitType(string name, int waterNeeded, int points)
    {
        // "this.name" -> sinifin field'i, "name" -> parametre
        this.name = name;

        // Kucuk bir koruma: bir meyve en az 1 kez sulanmali.
        if (waterNeeded < 1)
        {
            waterNeeded = 1;
        }
        this.waterNeeded = waterNeeded;

        // Puan negatif olamaz.
        if (points < 0)
        {
            points = 0;
        }
        this.points = points;
    }
}
