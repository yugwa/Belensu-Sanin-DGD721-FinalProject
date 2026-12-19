// ROL: INTERFACE (arayuz)
// Bir sozlesmedir: "Beni kullanan her sinifin Restart() metodu olacak."
// Icinde kod yok, sadece metodun imzasi var.
// Gardener ve FruitPlant kullaniyor: ikisi de oyun basa donunce sifirlanmali.
// Ikisinin ortak bir base class'i yok ama ayni sozlesmeyi paylasabiliyorlar.

public interface IRestartable
{
    void Restart();
}
