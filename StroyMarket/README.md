# StroyMarket — Tikinti materiallarının satışı və anbar uçotu

C# Windows Forms (.NET 8).

## İşə salmaq
1. .NET 8 SDK quraşdırın.
2. Layihə qovluğunda: `dotnet run`  (və ya StroyMarket.csproj-u Visual Studio 2022-də açın və F5 basın)

## Fayl strukturu
- MainForm.Designer.cs — bütün controllar və event bağlantıları
- MainForm.cs          — proqramın məntiqi (event handler-lər)
- Models.cs            — Product, Sale, SaleItem
- DataStore.cs         — JSON faylda saxlama (%LocalAppData%\StroyMarket\data.json)
- Program.cs           — giriş nöqtəsi
