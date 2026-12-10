using UnityEngine;

// ROL: INCREASES THE VALUE (degeri artiran sey)
// Bahcedeki kuyu. Bahcivan kuyuya degdiginde kovasina su doldurur.
// Su miktari asla MaxWater'i gecemez, cunku Gardener.Water setter'indaki guard bunu engeller.

public class Well : MonoBehaviour
{
    [SerializeField] private int refillAmount = 4; // her ziyarette eklenen su

    private void OnTriggerEnter(Collider other)
    {
        Gardener gardener = other.GetComponent<Gardener>();
        if (gardener == null)
        {
            return;
        }

        if (gardener.IsFull)
        {
            Debug.Log("Kova zaten dolu.");
            return;
        }

        // SUYU ARTIR: ornegin su 8, refillAmount 4 ise 12 olmaz,
        // setter'daki guard sayesinde 10'da (MaxWater) kalir.
        gardener.Water = gardener.Water + refillAmount;

        Debug.Log("Kuyudan su alindi. Su: " + gardener.Water + " / " + gardener.MaxWater);
    }
}
