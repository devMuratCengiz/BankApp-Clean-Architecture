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

## GitHub'a Yükleme

1. **Git kurulu değilse** [git-scm.com](https://git-scm.com/download/win) adresinden indirip kurun.
2. Proje klasöründe terminal açıp:

```bash
git init
git add .
git commit -m "Initial commit: BankApp Clean Architecture"
```

3. GitHub'da **New repository** ile yeni bir repo oluşturun (örn. `BankApp`), README eklemeyin.
4. Oluşturduğunuz repo sayfasındaki komutlarla remote ekleyip push edin:

```bash
git remote add origin https://github.com/KULLANICI_ADIN/BankApp.git
git branch -M main
git push -u origin main
```

`KULLANICI_ADIN` yerine kendi GitHub kullanıcı adınızı yazın.
