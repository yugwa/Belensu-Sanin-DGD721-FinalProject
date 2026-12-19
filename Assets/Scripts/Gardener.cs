using UnityEngine;
using UnityEngine.InputSystem; // Projede yeni Input System acik oldugu icin klavyeyi buradan okuyoruz

// ROL: MAIN CHARACTER (ana karakter) + PROTECTED VALUE (korunan deger)
// Oyuncunun klavyeyle yonettigi bahcivan.
// Elinde bir sulama kovasi var: icindeki SU miktari bizim korunan degerimiz.
// MonoBehaviour oldugu icin bir GameObject'e eklenir ve CONSTRUCTOR KULLANILMAZ.
// Baslangic degerleri Start() icinde verilir.

public class Gardener : MonoBehaviour, IRestartable
{
    // [SerializeField] private: field private kalir (disaridaki kod erisemez)
    // ama Unity Inspector'da gorunur, degeri oradan ayarlanabilir.
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int maxWater = 10;   // kovanin alabilecegi en fazla su
    [SerializeField] private int startWater = 5;  // oyun basladiginda kovadaki su

    // Inspector'da gorunmeyen private field'lar
    private int water;
    private int score;
    private Vector3 startPosition;   // Restart'ta buraya doner

    // PROTECTED VALUE: Water
    // Setter'da bir GUARD (koruma) var:
    //   - su asla 0'in altina inemez
    //   - su asla maxWater'in ustune cikamaz
    // Baska scriptler "gardener.Water = ..." yazdiginda bu set blogu calisir.
    public int Water
    {
        get { return water; }
        set
        {
            if (value < 0)
            {
                value = 0;              // alt sinir
            }
            if (value > maxWater)
            {
                value = maxWater;       // ust sinir
            }
            water = value;
        }
    }

    // HESAPLANAN PROPERTY'ler (sadece get):
    // Bir field'da saklanmazlar, her okundugunda o anki su miktarindan hesaplanirlar.
    public bool IsEmpty
    {
        get { return water <= 0; }
    }

    public bool IsFull
    {
        get { return water >= maxWater; }
    }

    public int MaxWater
    {
        get { return maxWater; }
    }

    // GUARD'LI 2. PROPERTY: Score asla 0'in altina inemez.
    // "private set": herkes okuyabilir ama sadece Gardener'in kendisi degistirebilir.
    // Baska scriptler skoru ancak AddScore() ile artirabilir.
    public int Score
    {
        get { return score; }
        private set
        {
            if (value < 0)
            {
                value = 0;
            }
            score = value;
        }
    }

    // Start(): oyun basladiginda bir kez calisir.
    // MonoBehaviour'da constructor yerine baslangic degerlerini burada veriyoruz.
    private void Start()
    {
        startPosition = transform.position;
        Restart();
    }

    // INTERFACE METODU (IRestartable): bahcivani baslangic haline dondurur.
    public void Restart()
    {
        Water = startWater;   // field'a degil property'ye yaziyoruz -> guard burada da calisir
        Score = 0;
        transform.position = startPosition;
    }

    // Update(): her karede (frame) bir kez calisir.
    private void Update()
    {
        Move();
    }

    // WASD veya ok tuslari ile hareket
    private void Move()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return; // klavye bagli degilse hicbir sey yapma
        }

        float x = 0f;
        float z = 0f;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
        {
            z = z + 1f;
        }
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
        {
            z = z - 1f;
        }
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
        {
            x = x + 1f;
        }
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
        {
            x = x - 1f;
        }

        // normalized: capraz giderken daha hizli gitmesin diye yon vektorunun uzunlugu 1 yapilir
        Vector3 direction = new Vector3(x, 0f, z).normalized;

        // Time.deltaTime: hareket FPS'e bagli olmasin diye (her bilgisayarda ayni hiz)
        transform.Translate(direction * moveSpeed * Time.deltaTime, Space.World);
    }

    // Meyve olgunlastiginda FruitPlant bu metodu cagirir.
    public void AddScore(int amount)
    {
        if (amount > 0)
        {
            Score = Score + amount;
        }
    }

    // Ekrana basit yazi yazar (grafik notlanmadigi icin en kolay yol).
    private void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 400, 30), "Su: " + water + " / " + maxWater);
        GUI.Label(new Rect(10, 35, 400, 30), "Puan: " + score);

        if (IsEmpty)
        {
            GUI.Label(new Rect(10, 60, 400, 30), "Kova bos! Kuyuya git.");
        }
    }
}
