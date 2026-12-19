using UnityEngine;
using UnityEngine.InputSystem;

// ROL: BASE CLASS TIPINDE DIZI (array) + POLYMORPHISM
// Bahcedeki her seyi tek bir GardenObject[] dizisinde tutar.
//   Space -> "bahce turu": dizideki her nesnenin Apply() metodu cagrilir.
//   R     -> oyun basa doner: IRestartable olan her seyin Restart()'i cagrilir.
// Butun meyveler olgunlasinca oyun kazanilir.

public class GardenManager : MonoBehaviour
{
    [SerializeField] private Gardener gardener;

    // Dizinin tipi BASE CLASS (GardenObject). Bu yuzden icine
    // FruitPlant, Well ve Mole birlikte konabilir: hepsi birer GardenObject.
    [SerializeField] private GardenObject[] gardenObjects;

    [SerializeField] private int toursPerGame = 1;   // oyun basina tur hakki

    private int toursLeft;

    // HESAPLANAN PROPERTY: butun fideler olgun mu?
    public bool IsWon
    {
        get
        {
            foreach (GardenObject gardenObject in gardenObjects)
            {
                // "is": bu nesne bir FruitPlant mi? Oyleyse "plant" adiyla kullan.
                if (gardenObject is FruitPlant plant && !plant.IsRipe)
                {
                    return false;   // olgun olmayan bir fide bulundu
                }
            }
            return true;
        }
    }

    private void Start()
    {
        toursLeft = toursPerGame;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        // wasPressedThisFrame: tus basili tutulsa bile sadece bir kez calisir
        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            StartTour();
        }
        if (keyboard.rKey.wasPressedThisFrame)
        {
            RestartGame();
        }
    }

    private void StartTour()
    {
        if (toursLeft <= 0)
        {
            Debug.Log("Bahce turu hakkin kalmadi.");
            return;
        }

        toursLeft = toursLeft - 1;
        Debug.Log("Bahce turu basladi!");

        // POLYMORPHISM: satir hep ayni, ama her nesne KENDI Apply'ini calistirir.
        // Fide sulanir, kuyu su verir, kostebek su calar.
        // Burada "bu bir kuyu mu, fide mi?" diye if yazmaya gerek yok.
        foreach (GardenObject gardenObject in gardenObjects)
        {
            gardenObject.Apply(gardener);
        }
    }

    private void RestartGame()
    {
        toursLeft = toursPerGame;
        gardener.Restart();

        // INTERFACE KULLANIMI: nesne IRestartable ise sifirla.
        // Kuyu ve kostebekte degisen bir sey yok, onlar IRestartable degil.
        foreach (GardenObject gardenObject in gardenObjects)
        {
            if (gardenObject is IRestartable restartable)
            {
                restartable.Restart();
            }
        }
        Debug.Log("Oyun yeniden basladi.");
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(10, 85, 500, 30), "WASD: yuru   Space: bahce turu (" + toursLeft + ")   R: yeniden basla");

        if (IsWon)
        {
            GUI.Label(new Rect(10, 110, 500, 30), "KAZANDIN! Butun meyveler olgunlasti.");
        }
    }
}
