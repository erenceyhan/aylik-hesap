namespace AylikHesap;

internal sealed record Kalem(string Ad, decimal Tutar);

internal sealed record KalemHareketi(string KalemAdi, decimal Odenen, decimal Kalan);

internal sealed record AyPlani(
    int AyNo,
    DateTime TaksitTarihi,
    decimal ToplamOdeme,
    decimal AySonuKalan,
    List<KalemHareketi> Hareketler);

internal sealed record OdemePlani(
    List<Kalem> Kalemler,
    int TaksitSayisi,
    DateTime IlkTaksitTarihi,
    decimal ToplamTutar,
    decimal AylikSabitOdeme,
    List<AyPlani> Aylar);
