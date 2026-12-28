using System.Text.Json;

namespace SuDenge.Core;

public sealed record DepoVerisi(decimal Hedef, List<TuketimKaydi> Kayitlar);

public sealed class JsonDepo(string dosya)
{
    public DepoVerisi Yukle() => File.Exists(dosya)
        ? JsonSerializer.Deserialize<DepoVerisi>(File.ReadAllText(dosya)) ?? new(500, [])
        : new(500, []);

    public void Kaydet(DepoVerisi veri)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(dosya))!);
        File.WriteAllText(dosya, JsonSerializer.Serialize(veri, new JsonSerializerOptions { WriteIndented = true }));
    }
}
