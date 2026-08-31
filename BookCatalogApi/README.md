BookCatalog API

A book catalog REST API built with ASP.NET Core Minimal APIs, created as a hands-on learning project to practice the Repository pattern, dependency injection, custom exceptions, and a Service layer for business logic.

Bir kitap kataloğu REST API'si — ASP.NET Core Minimal API ile yapıldı. Repository pattern, dependency injection, özel (custom) exception'lar ve iş mantığı (business logic) için bir Service katmanı pratik etmek amacıyla sıfırdan yazılan bir öğrenme projesi.

What this project does / Bu proje ne yapıyor

An in-memory API that lets you add books to a catalog, list all books, get a single book by id, and borrow a book — enforcing business rules like "you can't borrow a book that doesn't exist" or "you can't borrow a book that's already borrowed."

Kataloğa kitap ekleme, tüm kitapları listeleme, id'ye göre tek bir kitap getirme ve bir kitabı ödünç alma işlemlerini yapabilen, verileri hafızada (in-memory) tutan bir API. "Var olmayan bir kitap ödünç alınamaz" ve "zaten ödünç alınmış bir kitap tekrar ödünç alınamaz" gibi iş kurallarını uyguluyor.

Endpoints
Method	Route	Description (EN)	Açıklama (TR)
GET	/books	Returns all books	Tüm kitapları döner
POST	/books	Creates a new book from the request body	Gövdeden gelen bilgiyle yeni bir kitap oluşturur
GET	/books/{id}	Returns a single book by its id (route constraint: int)	Id'sine göre tek bir kitap döner (route kısıtı: int)
POST	/books/{id}/borrow	Marks a book as borrowed, enforcing business rules	Bir kitabı ödünç alınmış olarak işaretler, iş kurallarını uygular
Project structure / Proje yapısı
Models/
  BookItem.cs              → data shape (Id, Title, PublishedYear, IsAvailable, BorrowedDate)
Repositories/
  IBookRepository.cs       → contract: what can be done with book data
  InMemoryBookRepository.cs → real implementation, stores books in a List<BookItem>
Services/
  IBookService.cs          → contract: business rules around books
  BookService.cs           → real implementation: the BorrowBook rule
Exceptions/
  BookNotFoundException.cs → custom exception, thrown when a book id doesn't exist
What I learned and applied / Ne öğrendim, ne uyguladım

Repository pattern (EN): IBookRepository defines what can be done with book data (GetAll, GetById, SaveAsync); InMemoryBookRepository defines how. Endpoints and services depend on the interface, not the concrete class, so the storage could be swapped for a real database without changing any other code.

Repository pattern (TR): IBookRepository, kitap verisiyle NE yapılabileceğini tanımlıyor (GetAll, GetById, SaveAsync); InMemoryBookRepository ise bunun NASIL yapıldığını. Endpoint'ler ve servisler somut sınıfa değil interface'e bağımlı, bu yüzden depolama gerçek bir veritabanına değiştirilse bile başka hiçbir kod değişmez.

Service layer / business logic (EN): BookService.BorrowBook is where the actual business rules live — separate from both the controller/endpoint layer (HTTP concerns) and the repository layer (raw data access). This keeps each layer responsible for one thing (Single Responsibility Principle).

Service layer / business logic (TR): BookService.BorrowBook, gerçek iş kurallarının yaşadığı yer — hem endpoint katmanından (HTTP ile ilgili işler) hem de repository katmanından (ham veri erişimi) ayrı. Böylece her katman tek bir şeyden sorumlu olur (Single Responsibility Principle).

Custom exceptions (EN): BookNotFoundException follows the standard .NET exception pattern (the 3 required constructors plus a custom one carrying BookId), the same pattern used for OrderNotFoundException in an earlier project.

Custom exceptions (TR): BookNotFoundException, standart .NET exception kalıbını takip ediyor (3 zorunlu constructor + BookId taşıyan özel bir tane) — önceki bir projede OrderNotFoundException için kullanılan kalıbın aynısı.

Dependency injection (EN): Both IBookRepository and IBookService are registered as Singletons in Program.cs and injected directly into minimal API endpoint parameters.

Dependency injection (TR): Hem IBookRepository hem IBookService, Program.cs'te Singleton olarak kaydedildi ve doğrudan minimal API endpoint parametrelerine enjekte ediliyor.

Known limitations / Bilinen sınırlamalar
Data is stored in memory only — it resets every time the application restarts.
There's no global error handling middleware yet, so an unhandled exception (like BookNotFoundException) currently results in a generic 500 response instead of a clean 404/400 — a natural next improvement.
Veriler sadece hafızada tutuluyor — uygulama her yeniden başladığında sıfırlanıyor.
Henüz global bir error handling middleware'i yok, bu yüzden yakalanmamış bir exception (BookNotFoundException gibi) şu an genel bir 500 cevabı döndürüyor, düzgün bir 404/400 yerine — doğal bir sonraki geliştirme adımı bu.
How to run / Nasıl çalıştırılır
bash
dotnet run

Then visit https://localhost:{port}/swagger to explore and test the endpoints (port is shown in the console output).

Sonra https://localhost:{port}/swagger adresine git, endpoint'leri oradan keşfedip test edebilirsin (port, konsol çıktısında görünür).