# Kalite Yıkama Modülü

DevArchitecture (.NET 5) altyapısı ile yapılmış yıkama kalite kontrol projesi.

- `backend` : .NET Core Web API, Entity Framework Core, MSSQL
- `frontend` : Angular 11

## Çalıştırma

### Backend

Veritabanı bağlantısı `backend/WebAPI/appsettings.json` içindeki `DArchMsContext` alanındadır.
Varsayılan olarak SQL Server LocalDB kullanır. Veritabanı ilk çalıştırmada kendisi oluşur.

```powershell
dotnet run --project backend/WebAPI
```

API adresi: http://localhost:5000 (Swagger: http://localhost:5000/swagger)

### Frontend

```powershell
cd frontend
npm install
npm start
```

Adres: http://localhost:4200

## Giriş

- E posta: `admin@adminmail.com`
- Parola: `admin123`

## Örnek veriler

İlk çalıştırmada tablolar boşsa örnek order, makine, hata tanımları ve grup kullanıcıları kendiliğinden eklenir. Admin ile girip anasayfadan bölüm seçerek hemen kontrole başlanabilir.
Örnekler `backend/Business/Helpers/SeedDataMiddleware.cs` dosyasındadır.

## İlk kullanım

1. **Yönetim > Kullanıcılar** sayfasından kullanıcıları ekle. Giriş yapabilmeleri için anahtar simgesinden parola ver.
2. **Yönetim > Gruplar** sayfasında makinecileri `Machinist`, bölüm sorumlularını `Section Manager` grubuna ekle. Kontrol sayfasındaki listeler bu gruplardan gelir, bu yüzden grup adlarını değiştirme.
3. Kontrol yapacak kullanıcılara şu yetkileri **Kullanıcılar** veya **Gruplar** sayfasından ver: `GetOrdersQuery`, `GetMachinesQuery`, `GetDefectDefinitionsBySectionQuery`, `GetUsersByGroupNameQuery`, `CreateQualityControlCommand`, `CreateQualityControlDefectCommand`, `DeleteQualityControlDefectCommand`, `FinishQualityControlCommand`.
4. **Uygulama** menüsünden order, makine ve hata tanımlarını gir.
5. Anasayfadan bölüm seçip kontrole başla.
