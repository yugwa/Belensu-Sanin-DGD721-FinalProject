using UnityEngine;
using UnityEngine.InputSystem;

// ROL: BASE CLASS TIPINDE DIZI (array) + POLYMORPHISM
// Bahcedeki her seyi tek bir GardenObject[] dizisinde tutar.
// Oyuncu Space'e basinca "bahce turu" yapilir:
// dizideki her nesnenin Apply() metodu sirayla cagrilir.

public class GardenManager : MonoBehaviour
{
    [SerializeField] private Gardener gardener;

    // Dizinin tipi BASE CLASS (GardenObject). Bu yuzden icine
    // FruitPlant, Well ve Mole birlikte konabilir: hepsi birer GardenObject.
    [SerializeField] private GardenObject[] gardenObjects;

    [SerializeField] private int toursLeft = 1;   // oyuncunun kac tur hakki var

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
}
