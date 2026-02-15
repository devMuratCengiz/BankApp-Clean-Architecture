# BankApp - Kredilendirme Projesi

.NET 10 ve C# ile Clean Architecture + CQRS kullanılarak geliştirilen bankacılık kredilendirme uygulaması.

## Katman Yapısı

| Katman | Açıklama | Bağımlılıklar |
|--------|----------|----------------|
| **BankApp.Core** | Çekirdek katman. Tüm projelerde kullanılan ortak tipler, arayüzler, Result pattern. | Yok |
| **BankApp.Domain** | Domain entity'leri ve iş kuralları. | Core |
| **BankApp.Application** | Use case'ler, CQRS (Commands/Queries), arayüzler. | Core, Domain |
| **BankApp.Persistence** | Veri erişimi (EF Core DbContext, repository implementasyonları). | Core, Domain, Application |
| **BankApp.WebApi** | HTTP API, controller'lar, DI kayıtları. | Application, Persistence |

## Çalıştırma

```bash
dotnet run --project src/BankApp.WebApi/BankApp.WebApi.csproj
```

## Proje Referansları (Clean Architecture)

- **Core** → Hiçbir projeye bağımlı değil.
- **Domain** → Core
- **Application** → Core, Domain
- **Persistence** → Core, Domain, Application
- **WebApi** → Application, Persistence

CQRS için Command/Query sınıfları `Application` katmanında `Commands` ve `Queries` klasörlerinde tanımlanacak.


