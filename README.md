# Patika Code First Yaklaşımı ile Veri Tabanı Oluşturma

Bu proje, Entity Framework Core kullanarak Code First yaklaşımıyla bir veri tabanı oluşturmayı gösterir.

## Proje Yapısı

```
PatikaCodeFirst/
├── Models/
│   ├── Movie.cs          # Film entity sınıfı
│   └── Game.cs           # Oyun entity sınıfı
├── Data/
│   └── PatikaFirstDbContext.cs  # DbContext sınıfı
├── Program.cs            # Ana program dosyası
├── PatikaCodeFirst.csproj # Proje dosyası
└── README.md             # Bu dosya
```

## Veri Tabanı Yapısı

### Movie Tablosu
- **Id**: int, birincil anahtar ve otomatik artan
- **Title**: string, filmin başlığı (maksimum 200 karakter)
- **Genre**: string, filmin türü (maksimum 100 karakter)
- **ReleaseYear**: int, filmin çıkış yılı

### Game Tablosu
- **Id**: int, birincil anahtar ve otomatik artan
- **Name**: string, oyunun adı (maksimum 200 karakter)
- **Platform**: string, oyunun oynandığı platform (maksimum 100 karakter)
- **Rating**: decimal, oyunun puanı (0 ile 10 arasında, 3,1 formatında)

## Veri Tabanı Bilgileri

- **Context Sınıfı**: `PatikaFirstDbContext`
- **Veri Tabanı İsmi**: `PatikaCodeFirstDb1`
- **Tablolar**: `Movies` ve `Games`
- **Bağlantı**: LocalDB kullanılmaktadır

## Gereksinimler

- .NET 8.0
- Microsoft.EntityFrameworkCore (8.0.0)
- Microsoft.EntityFrameworkCore.SqlServer (8.0.0)
- Microsoft.EntityFrameworkCore.Tools (8.0.0)

## Kurulum ve Çalıştırma

1. Projeyi klonlayın veya indirin
2. Terminal/Command Prompt'ta proje dizinine gidin
3. Paketleri yükleyin:
   ```bash
   dotnet restore
   ```
4. Projeyi çalıştırın:
   ```bash
   dotnet run
   ```

## Özellikler

- **Code First Yaklaşımı**: Veri tabanı şeması kod ile tanımlanır
- **Otomatik Veri Tabanı Oluşturma**: `EnsureCreated()` metodu ile
- **Örnek Veri**: Program çalıştırıldığında örnek film ve oyun verileri eklenir
- **Veri Listeleme**: Eklenen veriler konsola yazdırılır

## Örnek Veriler

### Filmler
- The Dark Knight (Action, 2008)
- Inception (Sci-Fi, 2010)
- Pulp Fiction (Crime, 1994)
- The Shawshank Redemption (Drama, 1994)
- Forrest Gump (Drama, 1994)

### Oyunlar
- The Witcher 3 (PC, 9.5)
- Red Dead Redemption 2 (PlayStation, 9.0)
- Cyberpunk 2077 (PC, 7.5)
- God of War (PlayStation, 9.2)
- Halo Infinite (Xbox, 8.5)

## Entity Framework Komutları

Veri tabanı ile ilgili işlemler için aşağıdaki komutları kullanabilirsiniz:

```bash
# Migration oluşturma
dotnet ef migrations add InitialCreate

# Veri tabanını güncelleme
dotnet ef database update

# Veri tabanını silme
dotnet ef database drop
```

## Notlar

- Bu proje LocalDB kullanır, SQL Server Express'in yüklü olması gerekebilir
- Veri tabanı otomatik olarak oluşturulur ve örnek veriler eklenir
- Her çalıştırmada aynı veriler tekrar eklenmez (kontrol mekanizması vardır)

## Lisans

Bu proje eğitim amaçlı oluşturulmuştur.
