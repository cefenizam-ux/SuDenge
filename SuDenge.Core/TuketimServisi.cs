namespace SuDenge.Core;

public abstract class Kullanici
{
    public string Ad { get; }
    protected Kullanici(string ad) => Ad = string.IsNullOrWhiteSpace(ad)
        ? throw new ArgumentException("Ad boş olamaz.") : ad.Trim();
    public abstract bool HedefDuzenleyebilir { get; }
    public virtual string RolAdi => "Kullanıcı";
}

public sealed class Yonetici(string ad) : Kullanici(ad)
{
    public override bool HedefDuzenleyebilir => true;
    public override string RolAdi => "Yönetici";
}

public sealed class Sakin(string ad, string birim) : Kullanici(ad)
{
    public string Birim { get; } = birim;
    public override bool HedefDuzenleyebilir => false;
    public override string RolAdi => "Sakin";
}

public sealed record TuketimKaydi(string Birim, DateTime Tarih, decimal Litre);

public interface ITuketimRaporu
{
    decimal ToplamLitre();
    IReadOnlyList<TuketimKaydi> Listele(Kullanici kullanici);
}

public class TuketimServisi : ITuketimRaporu
{
    private readonly List<TuketimKaydi> _kayitlar;
    public decimal GunlukHedef { get; private set; }
    public TuketimServisi(IEnumerable<TuketimKaydi>? kayitlar = null, decimal hedef = 500)
    {
        if (hedef <= 0) throw new ArgumentException("Hedef pozitif olmalı.");
        _kayitlar = kayitlar?.ToList() ?? [];
        GunlukHedef = hedef;
    }

    public virtual void Ekle(string birim, DateTime tarih, decimal litre, Kullanici kullanici)
    {
        if (string.IsNullOrWhiteSpace(birim) || litre <= 0 || tarih.Date > DateTime.Today)
            throw new ArgumentException("Birim, geçmiş veya bugün için tarih ve pozitif litre girin.");
        birim = birim.Trim().ToUpperInvariant();
        if (kullanici is Sakin sakin && sakin.Birim != birim)
            throw new InvalidOperationException("Sakin yalnızca kendi birimine kayıt ekleyebilir.");
        if (_kayitlar.Any(k => k.Birim == birim && k.Tarih.Date == tarih.Date))
            throw new InvalidOperationException("Bu birim için o günün kaydı zaten var.");
        _kayitlar.Add(new TuketimKaydi(birim, tarih.Date, litre));
    }

    public void HedefAyarla(decimal hedef, Kullanici kullanici)
    {
        if (!kullanici.HedefDuzenleyebilir) throw new InvalidOperationException("Yönetici rolü gerekir.");
        if (hedef <= 0) throw new ArgumentException("Hedef pozitif olmalı.");
        GunlukHedef = hedef;
    }

    public virtual string DurumHesapla(decimal litre) => litre > GunlukHedef ? "Hedef aşıldı" : "Hedef içinde";
    public decimal ToplamLitre() => _kayitlar.Sum(k => k.Litre);
    public IReadOnlyList<TuketimKaydi> Listele(Kullanici kullanici) => _kayitlar
        .Where(k => kullanici is not Sakin s || k.Birim == s.Birim)
        .OrderByDescending(k => k.Tarih).ThenBy(k => k.Birim).ToList();
    public IReadOnlyList<TuketimKaydi> TumKayitlar() => _kayitlar.ToList();
}

public sealed class GunlukTuketimServisi(IEnumerable<TuketimKaydi>? kayitlar = null, decimal hedef = 500)
    : TuketimServisi(kayitlar, hedef)
{
    public override string DurumHesapla(decimal litre) => litre >= GunlukHedef * 1.5m
        ? "Yüksek tüketim" : base.DurumHesapla(litre);
}
