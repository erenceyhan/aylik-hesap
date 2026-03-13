namespace AylikHesap;

internal static class OdemePlanlayici
{
    public static OdemePlani Olustur(List<Kalem> kalemler, int taksitSayisi, DateTime ilkTaksitTarihi)
    {
        var toplamTutar = kalemler.Sum(x => x.Tutar);
        var aylikSabitOdeme = decimal.Round(toplamTutar / taksitSayisi, 2, MidpointRounding.AwayFromZero);

        var kalanlar = kalemler.ToDictionary(x => x.Ad, x => x.Tutar);
        var aylar = new List<AyPlani>();

        for (var ay = 1; ay <= taksitSayisi; ay++)
        {
            var toplamKalan = kalanlar.Values.Sum();
            if (toplamKalan <= 0)
            {
                break;
            }

            var buAyOdenecek = ay == taksitSayisi
                ? toplamKalan
                : decimal.Min(aylikSabitOdeme, toplamKalan);

            buAyOdenecek = decimal.Round(buAyOdenecek, 2, MidpointRounding.AwayFromZero);

            var kalanOdeme = buAyOdenecek;
            var hareketler = new List<KalemHareketi>();

            foreach (var kalem in kalemler)
            {
                if (kalanOdeme <= 0)
                {
                    break;
                }

                var kalemKalan = kalanlar[kalem.Ad];
                if (kalemKalan <= 0)
                {
                    continue;
                }

                var buKalemeOdenen = decimal.Min(kalanOdeme, kalemKalan);
                buKalemeOdenen = decimal.Round(buKalemeOdenen, 2, MidpointRounding.AwayFromZero);

                kalanlar[kalem.Ad] = decimal.Round(kalemKalan - buKalemeOdenen, 2, MidpointRounding.AwayFromZero);
                kalanOdeme = decimal.Round(kalanOdeme - buKalemeOdenen, 2, MidpointRounding.AwayFromZero);

                hareketler.Add(new KalemHareketi(kalem.Ad, buKalemeOdenen, kalanlar[kalem.Ad]));
            }

            aylar.Add(new AyPlani(
                ay,
                ilkTaksitTarihi.Date.AddMonths(ay - 1),
                buAyOdenecek,
                decimal.Round(kalanlar.Values.Sum(), 2, MidpointRounding.AwayFromZero),
                hareketler));
        }

        return new OdemePlani(
            kalemler,
            taksitSayisi,
            ilkTaksitTarihi.Date,
            decimal.Round(toplamTutar, 2, MidpointRounding.AwayFromZero),
            aylikSabitOdeme,
            aylar);
    }
}
