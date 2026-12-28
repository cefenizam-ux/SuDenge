using SuDenge.Core;
int count = 0;
void Check(bool value, string name) {
    if (!value) throw new Exception(name);
    Console.WriteLine("OK: " + name); count++;
}
void Reject(Action action, string name) {
    try { action(); } catch (InvalidOperationException) { Check(true, name); return; }
    throw new Exception(name);
}
var yonetici = new Yonetici("Yönetici");
var sakin = new Sakin("Sakin", "A-01");
var servis = new GunlukTuketimServisi();
servis.Ekle("A-01", DateTime.Today, 200, sakin);
Check(servis.ToplamLitre() == 200, "Toplam");
Reject(() => servis.Ekle("A-01", DateTime.Today, 100, sakin), "Tekrar kayıt engeli");
Reject(() => servis.Ekle("B-01", DateTime.Today, 100, sakin), "Birim yetkisi");
Reject(() => servis.HedefAyarla(300, sakin), "Hedef yetkisi");
servis.Ekle("B-01", DateTime.Today, 800, yonetici);
ITuketimRaporu rapor = servis;
Check(rapor.Listele(sakin).Count == 1 && rapor.Listele(yonetici).Count == 2, "Rol bazlı liste");
Check(servis.DurumHesapla(800) == "Yüksek tüketim", "Sanal metot");
servis.HedefAyarla(900, yonetici);
Check(servis.DurumHesapla(800) == "Hedef içinde", "Hedef güncelleme");
Console.WriteLine($"{count} kontrol başarılı.");
