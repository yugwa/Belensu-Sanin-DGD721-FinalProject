using UnityEngine;

// ROL: BASE CLASS (temel sinif / ust sinif)
// Bahcede bahcivani etkileyen her seyin ortak atasi (fide, kuyu...).
// "GardenObject : MonoBehaviour" -> MonoBehaviour'dan miras aliyor,
// bu yuzden child'lari da bir GameObject'e eklenebiliyor.
//
// ORTAK KOD SADECE BURADA:
// Dokunma kodu (OnTriggerEnter + GetComponent) tek bir kez burada yaziliyor.
// Child class'lar sadece "dokununca NE olacagini" Apply() icinde soyluyor.

public class GardenObject : MonoBehaviour
{
    // PROTECTED: private gibi disaridan erisilemez,
    // AMA bu siniftan miras alan child class'lar (FruitPlant, Well, Mole) kullanabilir.
    // Fide icin: harcanan su. Kuyu icin: eklenen su. Kostebek icin: calinan su.
    [SerializeField] protected int waterAmount = 2;

    // Bahcivan bu nesnenin trigger alanina girince Unity bu metodu cagirir.
    // private: child'lar bunu degistiremez, herkes icin ayni calisir.
    private void OnTriggerEnter(Collider other)
    {
        // Degen nesne bahcivan mi? Degilse (null) hicbir sey yapma.
        Gardener gardener = other.GetComponent<Gardener>();
        if (gardener == null)
        {
            return;
        }

        // Burada hangi Apply calisir? Nesne Well ise Well'in Apply'i,
        // FruitPlant ise FruitPlant'in Apply'i calisir (override sayesinde).
        Apply(gardener);
    }

    // VIRTUAL METOT: child class'lar bunu "override" ile kendi isine gore degistirebilir.
    // Buradaki hali ortak davranis: kim neye dokundu, su kac oldu, Console'a yaz.
    // Child'lar "base.Apply(gardener)" yazarak bu ortak davranisi da calistirabilir.
    // public: GardenManager da bu metodu GardenObject[] dizisi uzerinden cagiriyor.
    public virtual void Apply(Gardener gardener)
    {
        Debug.Log(gameObject.name + " -> Su: " + gardener.Water + " / " + gardener.MaxWater);
    }
}
