# 📘 Education CRM — Нақшаи пурраи лоиҳа барои 5 нафар (версияи 3 — мувофиқи лекцияҳо)

> Лоиҳа: системаи CRM барои маркази таълимӣ (ба монанди CRM Омӯз, вале соддатар).
> Технология: **ASP.NET Core Web API (.NET 10) + PostgreSQL + EF Core + ASP.NET Core Identity + JWT + Swagger**
> Иловагӣ: **IMemoryCache, BackgroundService (почта бо MailKit), CORS**
> Сохтор: **Clean Architecture (4 қабат)**
> Мӯҳлат: **1 рӯз (09:00–19:30)** — ҷадвали пурра дар қисми 9
> Репозиторий: **https://github.com/Norasov/CRM_OMUZ** (аллакай сохта шудааст, ҳамаи 4 нафар даъват шудаанд)

> 🆕 **Версияи 3 — чӣ иваз шуд (мувофиқи 13 лекцияи softclub.tj):**
> - **Корбарон — ASP.NET Core Identity:** `AppUser : IdentityUser<int>`, `UserManager`, `RoleManager`, нақшҳо дар `AspNetRoles`. BCrypt ва `User`-и худсохт нест шуданд.
> - **Ҷавобҳо — `GenericResponse<T>`** (`Success, Data, Message, Errors, Code`) ва **`PagedResponse<T>`** (`PageNumber, PageSize, TotalRecords, TotalPages`). Service хато намепартояд — `GenericResponse<T>.Fail(...)` бармегардонад. `ApiResponse`, `PagedResult`, `AppException` нест шуданд.
> - **Танзимоти EF — як Entity = як класс** дар `Infrastructure/Data/Configurations` (Fluent API).
> - **Кэш — фақат `IMemoryCache`:** рӯйхати курсҳо ва Dashboard кэш мешаванд, баъди ҳар тағйирот калид нест карда мешавад.
> - **Почта дар фон:** баъди регистратсия ба корбар мактуб меравад (`EmailSenderWorker : BackgroundService` + MailKit). Инчунин «паролро фаромӯш кардам».
> - **CORS:** фронтенд аз `localhost:3000 / 5173 / 4200` ба backend дархост фиристода метавонад (қисми 13).
> - **Seed — фақат нақшҳо ва як admin** (`admin` / `admin123`). Manager, устодон ва дигаронро admin худаш месозад.
> - **Мактубҳо — матни оддӣ** (бе HTML). Паролҳо ва танзимоти шахсӣ — дар **user-secrets**, на дар `appsettings.json`.
> - **Услуби код:** primary constructor ва LINQ фақат method syntax (қисми 7, бандҳои 15–16).
> - **Роутҳо бе версия:** `/api/...` (API Versioning истифода намешавад).
> - Ҳамаи ин қисмҳоро **Team Lead аллакай сохтааст** — дигарон фақат истифода мебаранд.

---

## 👥 Даста ва масъулиятҳо (кӯтоҳ)

| № | Даври 1 (то 13:00) | Масъул | Даври 2 (баъди нисфирӯзӣ) |
|---|---|---|---|
| 1 | **Student** | **Abduvali** | Lead (лидҳо) + профили донишҷӯ |
| 2 | **Course** | **Saad** | Payment (пардохтҳо, қарздорҳо) |
| 3 | **Group + StudentGroup** | **Muhammad Ismatov** | Dashboard (омор) |
| 4 | **Mentor** | **Hikmat** | Attendance (давомот) |
| 5 | **Setup + Identity/Auth + User + почта + CORS** | **Muhammad** 👑 **Team Lead** | Review ва merge, Integration |

> ⚠️ **Чаро илова?** CRM бе **лидҳо, пардохтҳо, давомот, логин ва dashboard** CRM нест. Ин қисмҳо илова шуданд ва байни ҳама баробар тақсим карда шуданд.

> 🔄 **Чӣ тағйир ёфт (нисбат ба версияи аввал):**
> - **StudentGroup** аз Muhammad ба **Muhammad Ismatov** гузашт — ин давоми модули Group аст. Team Lead дар ҳамон вақт setup, auth ва merge-и ҳамаро мекунад; агар StudentGroup ҳам ба ӯ бошад, ҳама ӯро интизор мешаванд.
> - Ҷадвали вақт ба **1 рӯз** иваз шуд (дар версияи аввал ҷадвал барои 4 ҳафта буд).
> - Дар моделҳо майдонҳои норасо илова шуданд (қисми 3).
> - Барои `Program.cs` ҳар кас файли регистратсияи худро дорад — конфликт намешавад (қисми 7).

> ⚡ **Ҳамаи Entity-ҳо, AppDbContext ва Migration-ро Muhammad соати 09:15–10:00 месозад.** Дигарон Entity наменависанд — дар ҳамин вақт DTO ва Validator-ҳои худро менависанд (барои онҳо Entity лозим нест). Entity-ҳо дар қисми 3.4 пурра нишон дода шудаанд.

---

## 1. Мо чӣ месозем?

Система барои идора кардани маркази таълимӣ:

- **Лидҳо** — одамоне, ки занг заданд ё барои курс шавқ доранд
- **Донишҷӯён** — онҳое, ки аллакай мехонанд
- **Курсҳо** — масалан C#, Frontend, English
- **Устодон** — касоне, ки дарс медиҳанд
- **Гурӯҳҳо** — курс + устод + рӯзҳо ва вақти дарс
- **Пардохтҳо** — кӣ чӣ қадар пардохт, кӣ қарздор аст
- **Давомот** — кӣ ба дарс омад, кӣ наомад
- **Dashboard** — омори умумӣ барои роҳбар

**Мисол:** Марказ курси C# дорад → барои он гурӯҳи «C# 01» месозад (Ду/Чор/Ҷум, 14:00–15:30) → устод Ҳикматро таъин мекунад → донишҷӯёнро ба гурӯҳ илова мекунад → донишҷӯён ҳар моҳ пардохт мекунанд → устод ҳар дарс давомот мегирад.

---

## 2. Сохтори Solution

Ҳама дар **як Solution** кор мекунанд:

```
CRM_OMUZ/
├── EducationCRM.slnx       ← файли Solution (формати нав)
├── .gitignore            ← бо `dotnet new gitignore`
│
├── Domain/
│   ├── Entities/        ← ҳамаи моделҳо (Muhammad)
│   ├── Enums/           ← статусҳо, WeekDays (Muhammad)
│   ├── Constants/       ← Roles — номи нақшҳо (Muhammad)
│   └── Common/          ← BaseEntity (Muhammad)
│
├── Application/
│   ├── DTOs/            ← ҳар модул папкаи худро дорад
│   ├── Interfaces/      ← IStudentService, IStudentRepository ...
│   ├── Services/        ← StudentService ...
│   ├── Validators/      ← FluentValidation
│   └── Common/          ← GenericResponse, PagedResponse, PagedFilter, CacheKeys, EmailTemplates (Muhammad)
│
├── Infrastructure/
│   ├── Data/            ← AppDbContext, Seed (Muhammad)
│   │   └── Configurations/  ← як Entity = як класси Fluent API (Muhammad)
│   ├── Auth/            ← JwtTokenService (Muhammad)
│   ├── Email/           ← SmtpEmailSender (MailKit), EmailSenderWorker (BackgroundService) (Muhammad)
│   ├── Repositories/    ← StudentRepository ...
│   └── Migrations/      ← ФАҚАТ Team Lead!
│
└── WebAPI/
    ├── Controllers/     ← BaseController (Muhammad) + Controller-и ҳар нафар
    ├── Extensions/      ← файли регистратсияи ҳар нафар (қисми 7), CORS
    ├── Middleware/      ← ExceptionMiddleware (Muhammad)
    ├── Program.cs       ← ФАҚАТ Muhammad
    └── appsettings.json
```

Ҳар нафар модули худро дар ҳамин 4 қабат месозад. Масалан, **Abduvali** барои Student:

```
Application/DTOs/Student/CreateStudentDto.cs
Application/DTOs/Student/UpdateStudentDto.cs
Application/DTOs/Student/GetStudentDto.cs
Application/DTOs/Student/StudentFilter.cs         ← : PagedFilter (search, pageNumber, pageSize)
Application/Interfaces/IStudentRepository.cs
Application/Interfaces/IStudentService.cs
Application/Services/StudentService.cs
Application/Validators/Student/CreateStudentValidator.cs
Infrastructure/Repositories/StudentRepository.cs
WebAPI/Controllers/StudentsController.cs        ← номи ҷамъ → /api/students
WebAPI/Extensions/StudentModule.cs        ← регистратсияи сервисҳо
```

(`Domain/Entities/Student.cs`-ро Muhammad аллакай сохтааст.)

### Робитаи қабатҳо (project references)

```
WebAPI         → Application, Infrastructure
Infrastructure → Application, Domain
Application    → Domain
Domain         → (ба ҳеҷ чиз)
```
- Ҳамаи робитаҳо **ба дарун** — ба Domain. Domain аз қабатҳои дигар хабар надорад; Application намедонад, ки база PostgreSQL ва почта Gmail аст.
- **Интерфейс** дар Application (`IUserRepository`, `IEmailSender`), **амалисозӣ** дар Infrastructure (`UserRepository`, `SmtpEmailSender`). DI (`Program.cs`, `*Module.cs`) онҳоро мепайвандад.
- WebAPI Domain-ро тавассути Application мебинад (робитаи транзитивӣ) — масалан `Roles` дар `[Authorize]`. Controller Entity барнамегардонад, фақат DTO.
- Робитаи даврӣ (Application ↔ Infrastructure) дар .NET манъ аст — build намешавад.

---

## 3. Database (Моделҳо)

### 3.1 Ҳамаи моделҳо

| № | Модел | Масъул (CRUD) | Майдонҳо |
|---|---|---|---|
| 1 | **AppUser** (Identity) | Muhammad | Id, FullName, UserName, Email, PasswordHash, PhoneNumber, IsActive, CreatedAt (+ нақш дар AspNetUserRoles) |
| 2 | **Lead** | Abduvali | Id, FullName, Phone, Source, Status, Comment, CourseId?, **StudentId?**, CreatedAt |
| 3 | **Student** | Abduvali | Id, FullName, Phone, BirthDate?, Address?, IsActive, UserId?, CreatedAt |
| 4 | **Course** | Saad | Id, Name, Description, **Price (нархи моҳона)**, DurationMonths, IsActive, CreatedAt |
| 5 | **Mentor** | Hikmat | Id, FullName, Phone, Specialization, Salary, **UserId?** (барои логини устод), CreatedAt |
| 6 | **Group** | Muhammad Ismatov | Id, Name, CourseId, MentorId, **LessonDays (WeekDays)**, StartTime, **EndTime**, Room, StartDate, EndDate?, Status, MaxStudents |
| 7 | **StudentGroup** | Muhammad Ismatov | Id, StudentId, GroupId, JoinedAt, IsActive |
| 8 | **Payment** | Saad | Id, StudentId, GroupId, Amount, **ForMonth ("2026-12")**, Method, PaidAt, Comment |
| 9 | **Attendance** | Hikmat | Id, StudentId, GroupId, LessonDate, Status — **индекси уникалӣ (StudentId, GroupId, LessonDate)** |
| 10 | **EmailMessage** | Muhammad | Id, To, Subject, Body, IsSent, SentAt?, Attempts, LastError? — навбати почта (outbox) |

`BaseEntity` (Id, CreatedAt, UpdatedAt) — ҷадвал нест, ҳамаи моделҳо аз он мерос мегиранд (ба ҷуз `AppUser`, ки аз `IdentityUser<int>` мерос мегирад).

Identity худаш ин ҷадвалҳоро месозад: `AspNetUsers` (AppUser), `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens`, `AspNetRoleClaims`.

**Чаро ин майдонҳо илова шуданд:**
- `Group.LessonDays` — бе он маълум нест, ки дарс кадом рӯзҳост; `EndTime` — бе он ҷадвал ва санҷиши «як утоқ дар як вақт» сохта намешавад.
- `Payment.ForMonth` — ҳама бояд як формат истифода баранд (`"yyyy-MM"`), вагарна қарздорҳо нодуруст ҳисоб мешаванд.
- `Attendance` индекси уникалӣ — давомоти як дарсро ду бор сабт кардан намешавад.
- `Lead.StudentId` — пас аз табдил маълум аст, ки лид кадом донишҷӯ шуд.
- `Mentor.UserId` — устод бо логини худ фақат гурӯҳҳои худро мебинад.

### 3.2 Enum-ҳо (модели алоҳида нестанд)

```csharp
// Нақшҳо enum нестанд — онҳо дар Identity (AspNetRoles). Номҳо дар Domain/Constants/Roles.cs:
public static class Roles
{
    public const string Admin = "Admin", Manager = "Manager", Mentor = "Mentor", Student = "Student";
    public const string AdminOrManager = "Admin,Manager";         // [Authorize(Roles = Roles.AdminOrManager)]
    public const string Staff = "Admin,Manager,Mentor";
    public static readonly string[] All = { Admin, Manager, Mentor, Student };
}

public enum LeadStatus       { New, Called, TrialLesson, Enrolled, Rejected }
public enum LeadSource       { Instagram, Telegram, Friend, Website, Other }
public enum GroupStatus      { Waiting, Active, Finished }
public enum PaymentMethod    { Cash, Card, Transfer }
public enum AttendanceStatus { Present, Absent, Late }

// [Flags] — дар як майдон якчанд рӯз нигоҳ дошта мешавад. Рақамҳо дараҷаҳои 2 мебошанд (1, 2, 4, 8 ...),
// барои ҳамин ҳар маҷмӯъ як рақами ягона медиҳад: Ду+Чор+Ҷум = 1 + 4 + 16 = 21
[Flags]
public enum WeekDays { None = 0, Mon = 1, Tue = 2, Wed = 4, Thu = 8, Fri = 16, Sat = 32, Sun = 64 }
// Мисол: Ду/Чор/Ҷум = WeekDays.Mon | WeekDays.Wed | WeekDays.Fri    (дар база: "Mon, Wed, Fri")
// Санҷиш: group.LessonDays.HasFlag(WeekDays.Wed) → true
```

### 3.3 Робитаҳо

```
Course  1 ──── * Group
Mentor  1 ──── * Group
Group   1 ──── * StudentGroup * ──── 1 Student
Student 1 ──── * Payment
Group   1 ──── * Payment
Student 1 ──── * Attendance
Group   1 ──── * Attendance
Course  1 ──── * Lead
Student 1 ──── 0..1 Lead
AppUser 1 ──── 0..1 Student
AppUser 1 ──── 0..1 Mentor
AppUser * ──── * Role        (AspNetUserRoles — Identity)
```

### 3.4 Entity-ҳо (Muhammad айнан ҳаминро месозад)

```csharp
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }      // ҳамеша UTC
    public DateTime? UpdatedAt { get; set; }
}

// ASP.NET Core Identity: Id, UserName, Email, PasswordHash, PhoneNumber ... аз IdentityUser<int>
public class AppUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;      // false → ворид шуда наметавонад
    public DateTime CreatedAt { get; set; }
}

public class Lead : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public LeadSource Source { get; set; }
    public LeadStatus Status { get; set; } = LeadStatus.New;
    public string? Comment { get; set; }
    public int? CourseId { get; set; }
    public Course? Course { get; set; }
    public int? StudentId { get; set; }
    public Student? Student { get; set; }
}

public class Student : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateOnly? BirthDate { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public int? UserId { get; set; }
    public AppUser? User { get; set; }
    public List<StudentGroup> StudentGroups { get; set; } = new();
    public List<Payment> Payments { get; set; } = new();
    public List<Attendance> Attendances { get; set; } = new();
}

public class Course : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }            // нархи як моҳ (сомонӣ)
    public int DurationMonths { get; set; }
    public bool IsActive { get; set; } = true;
    public List<Group> Groups { get; set; } = new();
}

public class Mentor : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public int? UserId { get; set; }
    public AppUser? User { get; set; }
    public List<Group> Groups { get; set; } = new();
}

public class Group : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public int MentorId { get; set; }
    public Mentor Mentor { get; set; } = null!;
    public WeekDays LessonDays { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string Room { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public GroupStatus Status { get; set; } = GroupStatus.Waiting;
    public int MaxStudents { get; set; } = 15;
    public List<StudentGroup> StudentGroups { get; set; } = new();
}

public class StudentGroup : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;
    public DateTime JoinedAt { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Payment : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;
    public decimal Amount { get; set; }
    public string ForMonth { get; set; } = string.Empty;   // "2026-12"
    public PaymentMethod Method { get; set; }
    public DateTime PaidAt { get; set; }                   // UTC
    public string? Comment { get; set; }
}

public class Attendance : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;
    public DateOnly LessonDate { get; set; }
    public AttendanceStatus Status { get; set; }
}

// Навбати почта: Service мактубро ин ҷо менависад, EmailSenderWorker дар фон мефиристад
public class EmailMessage : BaseEntity
{
    public string To { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;   // матни оддӣ (бе HTML)
    public bool IsSent { get; set; }
    public DateTime? SentAt { get; set; }
    public int Attempts { get; set; }
    public string? LastError { get; set; }
}
```

**`AppDbContext : IdentityDbContext<AppUser, IdentityRole<int>, int>` (Muhammad):**
- Танзимот бо **Fluent API**, **як Entity = як класс** дар `Infrastructure/Data/Configurations/` (`CourseConfiguration : IEntityTypeConfiguration<Course>` ...). Дар `OnModelCreating`: `base.OnModelCreating(builder)` (ҷадвалҳои Identity) ва `ApplyConfigurationsFromAssembly(...)`.
- `decimal` (Price, Salary, Amount) → `HasPrecision(18, 2)`; `MaxLength` барои ҳамаи сатрҳо;
- ҳамаи enum-ҳо дар база ҳамчун матн (`"Active"`, `"Mon, Wed, Fri"`);
- индекси уникалӣ: `Attendance (StudentId, GroupId, LessonDate)`, `StudentGroup (StudentId, GroupId)`, `Course.Name`, `Mentor.UserId`; `UserName` ва `Email` — Identity;
- `Course → Group` ва `Mentor → Group`: `OnDelete(DeleteBehavior.Restrict)` — курс ё устодеро, ки гурӯҳ дорад, нест кардан намешавад; `Payment` ҳам `Restrict` (таърихи пул);
- `SaveChangesAsync`: `CreatedAt = DateTime.UtcNow` ва `UpdatedAt = DateTime.UtcNow` худкор.

---

## 4. Нақшҳо (Roles)

| Нақш | Чӣ кор карда метавонад |
|---|---|
| **Admin** | Ҳама чиз: корбар месозад, курс, устод, пардохт, dashboard |
| **Manager** | Лид, донишҷӯ, гурӯҳ, қабули пардохт. Ҳазфи пардохт ва сохтани корбар — не |
| **Mentor** | Фақат гурӯҳҳо ва ҷадвали худ, давомот мегирад |
| **Student** | Фақат профил, гурӯҳҳо, пардохтҳо ва давомоти худ (агар вақт расад) |

Нақшҳо дар **Identity** нигоҳ дошта мешаванд (`AspNetRoles`, `AspNetUserRoles`). Seed онҳоро бо `RoleManager` месозад, корбарро бо `UserManager.AddToRoleAsync` ба нақш мепайвандад. Нақш ҳангоми login ба **JWT** (`ClaimTypes.Role`) меравад.

Дар Controller бо атрибут:
```csharp
[Authorize(Roles = Roles.Admin)]            // фақат Admin
[Authorize(Roles = Roles.AdminOrManager)]   // "Admin,Manager" — вергул = Ё (OR)
[Authorize]                                 // ҳар корбари воридшуда
[AllowAnonymous]                            // бе токен (login)
```

- **401** — токен нест ё кӯҳна (кӣ будани шумо маълум нест). **403** — шумо маълум, вале нақш иҷозат намедиҳад. Ҳарду дар шакли `GenericResponse` бармегарданд.
- Барои «фақат гурӯҳҳои худ» — `User.GetUserId()` (аз токен) ва `Mentor`-ро бо `UserId` меёбем.
- Агар нақши корбар иваз шавад — токени нав лозим (аз нав login).

---

## 5. Вазифаҳои ҳар нафар

---

### 👤 1) STUDENT + LEAD — **Abduvali**

**Даври 1: Student**
- DTOs (Create, Update, Get), Validator-ҳо
- IStudentRepository, StudentRepository
- IStudentService, StudentService
- StudentsController
- CRUD + ҷустуҷӯ (бо ном ва телефон) + pagination (`StudentFilter : PagedFilter` → `PagedResponse<GetStudentDto>`)
- `DELETE` — ҳазфи нарм: `IsActive = false`

**Даври 2: Lead + профили донишҷӯ**
- Lead: DTOs, Repository, Service, Controller
- Тағйир додани статуси лид
- **«Лидро ба донишҷӯ табдил додан»** — аз Lead як Student месозад, `Lead.StudentId`-ро пур мекунад ва статусро `Enrolled` мекунад (дар як transaction)
- Санҷиш: лид бо ҳамин телефон аллакай ҳаст? → хато бо паёми фаҳмо
- **Профили донишҷӯ**: гурӯҳҳо, пардохтҳо, давомот — маълумотро дар `StudentRepository` бо `Include` аз ҷадвалҳои `StudentGroups`, `Payments`, `Attendances` мехонад (хондан мумкин аст, ба модулҳои дигарон интизор шудан лозим нест)

**API:**
```
GET    /api/students?search=&pageNumber=1&pageSize=10
GET    /api/students/{id}
GET    /api/students/{id}/profile
POST   /api/students
PUT    /api/students/{id}
DELETE /api/students/{id}

GET    /api/leads?status=New&pageNumber=1&pageSize=10
GET    /api/leads/{id}
POST   /api/leads
PUT    /api/leads/{id}
PATCH  /api/leads/{id}/status
POST   /api/leads/{id}/convert        ← лид → донишҷӯ
DELETE /api/leads/{id}
```

**Branch:** `feature/student`, баъд `feature/lead`

---

### 👤 2) COURSE + PAYMENT — **Saad**

**Даври 1: Course**
- DTOs, Repository, Service, Controller
- CRUD + ҷустуҷӯ + фаъол/ғайрифаъол кардан
- `DELETE`: агар курс гурӯҳ дошта бошад — хато «Курс гурӯҳ дорад, аввал онро ғайрифаъол кунед»
- Номи курс уникалӣ аст — пеш аз сохтан санҷед (409)
- 💾 **Кэш (IMemoryCache):** `GET /api/courses` (бе филтр) ва `GET /api/courses/{id}` кэш мешаванд — калидҳо `CacheKeys.CoursesAll`, `CacheKeys.Course(id)`, `CacheKeys.DefaultOptions` (sliding 2 дақ, absolute 30 дақ). Баъди **Create / Update / Delete / PATCH active** — `_cache.Remove(...)` барои ҳарду калид. Пардохтҳо ва қарздорҳоро **кэш накунед** — бояд ҳамеша дақиқ бошанд.

**Даври 2: Payment** (CRUD-и Course хурд аст, барои ҳамин пардохт ба Saad)
- DTOs, Repository, Service, Controller
- Қабули пардохт. Санҷишҳо: донишҷӯ воқеан дар ҳамин гурӯҳ ҳаст (`StudentGroups`, `IsActive = true`)? `Amount > 0`? `ForMonth` дар формати `"yyyy-MM"`?
- Таърихи пардохтҳо бо филтр (донишҷӯ, гурӯҳ, сана) + pagination
- **Қарздорҳо барои моҳи `M`:** барои ҳар `StudentGroup`-и фаъол → `Course.Price − (суммаи Payment-ҳо бо ҳамин StudentId, GroupId ва ForMonth = M)`. Агар > 0 бошад — қарздор.
- Даромади моҳона (барои Dashboard): суммаи `Amount` аз рӯи `PaidAt` дар ҳар моҳ

**API:**
```
GET    /api/courses?search=&isActive=
GET    /api/courses/{id}
POST   /api/courses
PUT    /api/courses/{id}
PATCH  /api/courses/{id}/active
DELETE /api/courses/{id}

GET    /api/payments?studentId=&groupId=&from=&to=&pageNumber=1&pageSize=10
GET    /api/payments/{id}
POST   /api/payments
DELETE /api/payments/{id}                ← фақат Admin
GET    /api/payments/student/{studentId}
GET    /api/payments/debtors?month=2026-12
GET    /api/payments/income?year=2026
```

**Branch:** `feature/course`, баъд `feature/payment`

---

### 👤 3) GROUP + STUDENTGROUP + DASHBOARD — **Muhammad Ismatov**

**Даври 1 (қисми а): Group**
- DTOs, Repository, Service, Controller
- CRUD
- Гурӯҳҳо аз рӯи курс, аз рӯи устод, гурӯҳҳои фаъол
- Тағйири статус (Waiting → Active → Finished; баргашт ба қафо — не)
- Санҷиш ҳангоми сохтан: CourseId ва MentorId воқеан ҳастанд? `StartTime < EndTime`? `LessonDays != None`?
- **Санҷиши якхӯрӣ (конфликт):** як утоқ ё як устод дар ҳамон рӯз ва вақт дар ду гурӯҳи фаъол буда наметавонад
- **Ҷадвал:** ҳамаи гурӯҳҳо бо рӯз ва соат (барои ҷадвали ҳафтагӣ)

**Даври 1 (қисми б): StudentGroup** (бояд то 13:00 merge шавад — Saad ва Hikmat ба он ниёз доранд)
- DTOs, Repository, Service, Controller
- Илова кардани донишҷӯ ба гурӯҳ. Санҷиш: ҷой ҳаст (`MaxStudents`)? Донишҷӯ аллакай дар гурӯҳ нест? Гурӯҳ `Finished` нест?
- Хориҷ кардан аз гурӯҳ (`IsActive = false`)
- Донишҷӯёни гурӯҳ / гурӯҳҳои донишҷӯ

**Даври 2: Dashboard** (вақте ки модулҳои дигар merge шуданд)
- Шумораи донишҷӯёни фаъол
- Шумораи гурӯҳҳои фаъол
- Даромади ҳамин моҳ
- Шумораи қарздорҳо (ҳамон формулаи Saad)
- Лидҳои нав дар ҳамин моҳ
- Маълумотро бевосита аз `AppDbContext` мехонад (фақат хондан)
- 💾 **Кэш (IMemoryCache):** натиҷаи Dashboard 1 дақиқа кэш мешавад — `CacheKeys.Dashboard`, `CacheKeys.ShortOptions`

**API:**
```
GET    /api/groups?status=Active
GET    /api/groups/{id}
GET    /api/groups/course/{courseId}
GET    /api/groups/mentor/{mentorId}
GET    /api/groups/schedule
POST   /api/groups
PUT    /api/groups/{id}
PATCH  /api/groups/{id}/status
DELETE /api/groups/{id}

GET    /api/studentgroups/group/{groupId}
GET    /api/studentgroups/student/{studentId}
POST   /api/studentgroups
DELETE /api/studentgroups/{id}

GET    /api/dashboard
```

**Branch:** `feature/group`, `feature/student-group`, баъд `feature/dashboard`

---

### 👤 4) MENTOR + ATTENDANCE — **Hikmat**

**Даври 1: Mentor**
- DTOs, Repository, Service, Controller
- CRUD + ҷустуҷӯ
- Устодон аз рӯи курс (тавассути гурӯҳҳояшон)
- Омори устод: чанд гурӯҳ, чанд донишҷӯ
- `DELETE`: агар устод гурӯҳи фаъол дошта бошад — хато

**Даври 2: Attendance**
- DTOs, Repository, Service, Controller
- **Давомот гирифтан:** устод гурӯҳро интихоб мекунад → рӯйхати донишҷӯёни фаъоли гурӯҳ (`StudentGroups`) → барои ҳама якбора Present/Absent/Late
- Агар барои ҳамон сана давомот аллакай ҳаст — нав намесозад, балки иваз мекунад (upsert)
- Санҷиш: сана ба рӯзҳои дарси гурӯҳ (`LessonDays`) рост меояд?
- Mentor фақат барои гурӯҳҳои худ давомот мегирад
- Давомоти донишҷӯ (фоизи омадан)
- Давомоти гурӯҳ дар як сана

**API:**
```
GET    /api/mentors?search=
GET    /api/mentors/{id}
GET    /api/mentors/course/{courseId}
GET    /api/mentors/{id}/statistics
POST   /api/mentors
PUT    /api/mentors/{id}
DELETE /api/mentors/{id}

POST   /api/attendance                      ← барои тамоми гурӯҳ якбора
GET    /api/attendance/group/{groupId}?date=2026-12-11
GET    /api/attendance/student/{studentId}
GET    /api/attendance/student/{studentId}/percent
PUT    /api/attendance/{id}
```

**Branch:** `feature/mentor`, баъд `feature/attendance`

---

### 👤 5) SETUP + IDENTITY/AUTH + USER + INTEGRATION — **Muhammad** 👑 Team Lead

> ✅ Ҳамаи қисмҳои зерин **аллакай сохта ва санҷида шудаанд** (build, login, register + почта, reset-password, CORS, 401/403, кэш).

**09:15–10:00 — Setup (пеш аз ҳама!)**
- Solution ва 4 проект, references байни онҳо, NuGet-пакетҳо
- `BaseEntity`, ҳамаи Enum-ҳо, `Roles` (константаҳо)
- **ҲАМАИ Entity-ҳо** аз қисми 3.4 — айнан (`AppUser : IdentityUser<int>`, `EmailMessage`)
- `AppDbContext : IdentityDbContext<...>` ва **10 класси танзимот** дар `Data/Configurations` (Fluent API)
- Migration-и аввал (`InitialCreate`) — бо ҷадвалҳои Identity
- `GenericResponse<T>`, `PagedResponse<T>`, `PagedFilter`, `CacheKeys` — ҳама ҳамин форматро истифода мебаранд
- `BaseController` (`Result(response)` → коди HTTP аз `response.Code`), `ValidationFilter`, `ExceptionMiddleware` (фақат хатоҳои 500)
- Swagger бо тугмаи **Authorize**; ҳамаи роутҳо `/api/[controller]` (бо ҳарфҳои хурд)
- **CORS:** сиёсати `Frontend` — суроғаҳо аз `appsettings.json → Cors:AllowedOrigins` (қисми 13)
- **`builder.Services.AddMemoryCache()`** — `IMemoryCache` барои ҳама
- Файлҳои регистратсия барои ҳар нафар дар `WebAPI/Extensions/` ва даъвати онҳо дар `Program.cs`
- `git push` → дар Telegram: **«Setup тайёр аст, clone кунед!»**

**10:00–12:00 — Identity, Auth ва User**
- **ASP.NET Core Identity:** `AddIdentityCore<AppUser>().AddRoles<IdentityRole<int>>().AddEntityFrameworkStores<AppDbContext>()` — паролро `UserManager` hash мекунад (BCrypt лозим нест)
- **Login:** `UserManager.FindByNameAsync / FindByEmailAsync` → `SignInManager.CheckPasswordSignInAsync` (баъди 5 хато — қуфл 5 дақиқа) → `GetRolesAsync` → **JWT** (`IJwtTokenService`)
- Дар токен: `NameIdentifier` (UserId), `Name`, `Email`, `fullName`, `Role`; `ClockSkew = 0`
- **Register** (фақат Admin) → `CreateAsync` + `AddToRoleAsync` → 📧 **мактуби хушомад дар фон**
- **Forgot / Reset password:** `GeneratePasswordResetTokenAsync` → линк ба почта → `ResetPasswordAsync`. Ҷавоб ҳеҷ гоҳ нишон намедиҳад, ки email ҳаст ё не
- **Change password**, **Me**
- **Users (Admin):** рӯйхат бо филтр ва pagination (join бо `AspNetUserRoles`), бастан/кушодан (`IsActive`), рӯйхати нақшҳо
- 💾 Намунаи кэш: `UserService.GetByIdAsync` — `GetOrCreateAsync`; ҳангоми бастан — `_cache.Remove(...)`

**Почта дар фон (BackgroundService):**
- `IEmailQueue.EnqueueAsync(...)` мактубро дар ҷадвали `EmailMessages` менависад ва **фавран** бармегардад — ҷавоби `/register` интизори SMTP намешавад
- `EmailSenderWorker : BackgroundService` ҳар 5 сония: `IServiceScopeFactory` → scope-и нав → `AppDbContext` → мактубҳои `IsSent = false` → `IEmailSender` (MailKit, SMTP) → `IsSent = true`. Хато бошад — `Attempts++`, то 3 маротиба
- Мактубҳо **матни оддӣ** (бе HTML). Танзимоти Gmail (`Email:UserName`, `Email:Password` — App password) фақат дар **user-secrets**, на дар `appsettings.json`. Агар почта танзим нашуда бошад — регистратсия кор мекунад, мактуб намеравад ва сабаб дар `EmailMessages.LastError` ва дар лог навишта мешавад
- Gmail: Google Account → Security → 2-Step Verification → **App passwords** → парол (16 ҳарф). Баъд дар папкаи `WebAPI`:
  ```bash
  dotnet user-secrets init
  dotnet user-secrets set "Email:UserName" "yourmail@gmail.com"
  dotnet user-secrets set "Email:Password" "xxxxxxxxxxxxxxxx"
  dotnet user-secrets set "Email:FromEmail" "yourmail@gmail.com"
  ```

**12:00 то охир — Integration**
- Ҳамаи Pull Request-ҳоро санҷида бо тартиби қисми 8.8 merge мекунад
- Агар касе майдони нав дар Entity лозим дошт — Muhammad илова мекунад ва migration месозад
- Seed: фақат нақшҳо (`RoleManager`) ва **як администратор** (`admin` / `admin123`, ном: Muhammadjon). Manager ва устодонро admin худаш тавассути `POST /api/auth/register` месозад
- Санҷиши пурра бо Swagger ва аз фронтенд (CORS)

**API:**
```
POST   /api/auth/login                 ← логин ё email + парол → token
POST   /api/auth/register              ← фақат Admin; 📧 мактуби хушомад
GET    /api/auth/me
POST   /api/auth/change-password
POST   /api/auth/forgot-password       ← 📧 линк ба почта
POST   /api/auth/reset-password

GET    /api/users?search=&role=&isActive=&pageNumber=1&pageSize=10   ← фақат Admin
GET    /api/users/{id}
PATCH  /api/users/{id}/active
GET    /api/users/roles
```

**Branch:** `setup/initial`, `feature/auth`, `feature/seed`

---

## 6. Чизҳое, ки дар нақшаи ChatGPT набуданд ва илова шуданд

| Чиз | Чаро лозим | Кӣ |
|---|---|---|
| Lead (лидҳо) | CRM бе мизоҷони нав CRM нест | Abduvali |
| Payment + қарздорҳо | Қисми асосии CRM Омӯз | Saad |
| Attendance | Устод бояд давомот гирад | Hikmat |
| Dashboard | Роҳбар омори умумиро мебинад | Muhammad Ismatov |
| Ҷадвал (schedule) + санҷиши якхӯрӣ | Ҷадвали ҳафтагии дарсҳо | Muhammad Ismatov |
| Identity / JWT / нақшҳо | Бе логин ҳар кас ҳама чизро мебинад; паролҳо бехатар | Muhammad |
| Почта дар фон (BackgroundService + MailKit) | Мактуб баъди регистратсия ва барои иваз кардани парол | Muhammad |
| CORS | Фронтенд бояд ба API дархост фиристода тавонад | Muhammad |
| IMemoryCache | Курсҳо ва Dashboard тезтар, база камтар бор мешавад | Muhammad (инфра), Saad, Muhammad Ismatov |
| BaseEntity, GenericResponse, PagedResponse, BaseController | Ҳама дар як услуб кор кунанд | Muhammad |
| ExceptionMiddleware | Хатоҳо зебо баргардонида шаванд | Muhammad |
| FluentValidation | Санҷиши маълумоти воридшуда | Ҳар кас барои модули худ |
| Pagination ва ҷустуҷӯ | Вақте маълумот зиёд мешавад | Ҳар кас барои модули худ |
| Seed (нақшҳо + admin) | Бе он ҳеҷ кас ворид шуда наметавонад | Muhammad |
| Қоидаи Migrations | Конфликт нашавад | Muhammad |

---

## 7. Қоидаҳои умумии код (ҲАМА бояд риоя кунанд!)

1. **Ҳамаи ҷавобҳо бо `GenericResponse<T>`, рӯйхатҳо бо `PagedResponse<T>`** (дар `Application/Common`, аллакай ҳаст):
   ```csharp
   public class GenericResponse<T>
   {
       public bool Success { get; set; }
       public T? Data { get; set; }
       public string Message { get; set; } = string.Empty;
       public List<string> Errors { get; set; } = new();
       public int Code { get; set; }                       // 200, 201, 400, 404, 409 ...

       public static GenericResponse<T> Ok(T data, string message = "", int code = 200) => ...;
       public static GenericResponse<T> Fail(string message, int code = 400, List<string>? errors = null) => ...;
   }

   public class PagedResponse<T> : GenericResponse<List<T>>
   {
       public int PageNumber { get; set; }
       public int PageSize { get; set; }
       public int TotalRecords { get; set; }
       public int TotalPages { get; set; }
       public static PagedResponse<T> Create(List<T> data, int pageNumber, int pageSize, int totalRecords) => ...;
   }

   public class PagedFilter { public int PageNumber { get; set; } = 1; public int PageSize { get; set; } = 10; }  // макс. 100
   ```
   **Service** ҳамеша `Task<GenericResponse<...>>` бармегардонад, **Controller** тунук аст:
   ```csharp
   // Service
   var course = await _repository.GetByIdAsync(id);
   if (course is null) return GenericResponse<GetCourseDto>.Fail("Курс ёфт нашуд", 404);
   return GenericResponse<GetCourseDto>.Ok(ToDto(course));
   // сохта шуд:  return GenericResponse<GetCourseDto>.Ok(dto, "Курс сохта шуд", 201);

   // Controller
   [Route("api/[controller]")]
   public class CoursesController : BaseController
   {
       [HttpGet("{id:int}")]
       public async Task<IActionResult> GetById(int id) => Result(await _service.GetByIdAsync(id));
   }
   ```
   **Pagination — тартиб муҳим:** филтр (`Where`, фақат агар қимат бошад) → `CountAsync` → `OrderBy` → `Skip((PageNumber-1)*PageSize).Take(PageSize)` → `ToListAsync` → DTO → `PagedResponse<T>.Create(...)`.
2. **Номгузорӣ:** `StudentService`, `IStudentService`, `CreateStudentDto`, `GetStudentDto`.
3. **Entity-ро мустақим аз Controller барнагардонед** — ҳамеша DTO.
4. **Ҳамаи методҳо `async`** бошанд (`GetAllAsync`, `CreateAsync`).
5. **Вақт ҳамеша UTC:** `DateTime.UtcNow`, на `DateTime.Now`. Вагарна PostgreSQL (Npgsql) хато медиҳад. Барои сана бе вақт — `DateOnly`, барои соати дарс — `TimeOnly`.
6. **Migration насозед!** Агар ба Entity майдони нав лозим бошад — ба Muhammad гӯед, ӯ илова мекунад (Entity + класс дар `Data/Configurations` + migration).
7. **`AppDbContext` ва `Program.cs`-ро тағйир надиҳед** — фақат Muhammad.
8. **Регистратсияи сервисҳо — дар файли худ.** Muhammad дар setup барои ҳар нафар файл месозад, ҳар кас фақат файли худро пур мекунад:
   ```csharp
   // WebAPI/Extensions/StudentModule.cs  (Abduvali)
   public static class StudentModule
   {
       public static IServiceCollection AddStudentModule(this IServiceCollection services)
       {
           services.AddScoped<IStudentRepository, StudentRepository>();
           services.AddScoped<IStudentService, StudentService>();
           // Lead ҳам дар ҳамин ҷо
           return services;
       }
   }
   ```
   Файлҳо: `AuthModule.cs` (Muhammad), `StudentModule.cs` (Abduvali), `CourseModule.cs` (Saad), `GroupModule.cs` (Muhammad Ismatov), `MentorModule.cs` (Hikmat).
   Дар `Program.cs` Muhammad як бор ҳамаро даъват мекунад — дигар ҳеҷ кас `Program.cs`-ро намекушояд, конфликт намешавад.
9. **Маълумоти модули дигарро хондан мумкин аст** (дар Repository-и худ бо `AppDbContext`), **тағйир додан — не**. Масалан Saad дар `PaymentRepository` ҷадвали `StudentGroups`-ро мехонад, вале ба он чизе намеиловад.
10. **Хатоҳо:** дар Service `return GenericResponse<T>.Fail("Паёми фаҳмо", 409)` (ёфт нашуд — `Fail("...", 404)`). **Exception напартоед** — `ExceptionMiddleware` фақат хатоҳои пешбининашударо (500) мегирад.
11. **Роутҳо:** ҳар Controller — `[Route("api/[controller]")]`, мерос аз `BaseController`. Номи Controller ба ҷамъ: `CoursesController` → `/api/courses`.
12. **Кэш — фақат `IMemoryCache`** (Redis не). Калидҳо — фақат аз `CacheKeys` (Application/Common/CacheKeys.cs). Кэш кунед: курсҳо, Dashboard. Кэш накунед: пардохт, қарздор, давомот. **Баъди ҳар Create/Update/Delete — `_cache.Remove(калид)`.** Expiration — фақат «тӯри бехатарӣ», на ивази `Remove`.
    ```csharp
    var courses = await _cache.GetOrCreateAsync(CacheKeys.CoursesAll, async entry =>
    {
        entry.SetOptions(CacheKeys.DefaultOptions);      // sliding 2 дақ + absolute 30 дақ
        return await _repository.GetAllActiveAsync();
    });
    ```
13. **Нақшҳо:** `[Authorize(Roles = Roles.AdminOrManager)]` (Domain/Constants/Roles.cs). Корбарро мустақим аз `AppDbContext.Users` тағйир надиҳед — фақат `UserManager` (Muhammad).
14. **Почта:** агар ба модули шумо мактуб лозим шавад — `IEmailQueue.EnqueueAsync(to, subject, body)` (матни оддӣ). Мустақим SMTP накунед.
15. **Конструктор — primary constructor** (C# 12): параметрҳо дар паҳлуи номи класс, поён — майдони `readonly`:
    ```csharp
    public class CourseService(ICourseRepository repository, IMemoryCache cache) : ICourseService
    {
        private readonly ICourseRepository _repository = repository;
        private readonly IMemoryCache _cache = cache;
    }
    ```
16. **LINQ — фақат method syntax** (`.Where(...)`, `.Select(...)`, `.Join(...)`), query syntax (`from ... in ... select`) не.

---

## 8. 🐙 GitHub — дастури пурра

### 8.1 Аллакай иҷро шуд ✅

- Репозиторий **https://github.com/Norasov/CRM_OMUZ** (Public) сохта шуд.
- Даъват фиристода шуд: **abdulozodasadjon-lgtm, sattorov-it, Hikmat77, IsmatovMuhammad**.
- **Ҳар нафар:** почтаро кушоед ё ба https://github.com/Norasov/CRM_OMUZ/invitations равед ва **Accept** кунед.

### 8.2 Муҳаммад (Team Lead) — як маротиба, соати 09:15

1. Setup-ро месозад ва push мекунад:
   ```bash
   git clone https://github.com/Norasov/CRM_OMUZ.git
   cd CRM_OMUZ
   dotnet new gitignore
   # Solution, 4 проект, BaseEntity, Enums, Entity-ҳо, AppDbContext, Migration, GenericResponse ... месозад
   git add .
   git commit -m "setup: solution structure, entities, dbcontext, initial migration"
   git push origin main
   ```
   (Аввалин commit-ро мустақим ба `main` мегузорад — репозиторий холӣ аст.)
2. **Баъд аз ин** (ихтиёрӣ): Settings → Branches → Add rule барои `main` → ✅ Require a pull request before merging (**бе** «Require approvals» — дар 1 рӯз вақти интизорӣ нест).
3. Ба гурӯҳи Telegram менависад: **«Setup тайёр аст, clone кунед!»**

### 8.3 Ҳар нафар — як маротиба

Пеш аз 09:00 насб кунед: **.NET 10 SDK**, **PostgreSQL**, **Git**, Visual Studio ё Rider.

```bash
git config --global user.name "Hikmat"
git config --global user.email "hikmat@gmail.com"
dotnet tool install -g dotnet-ef

# баъди паёми Муҳаммад (агар базаи кӯҳна аз версияи пешин монда бошад — аввал онро нест кунед):
# dotnet ef database drop -p Infrastructure -s WebAPI
git clone https://github.com/Norasov/CRM_OMUZ.git
cd CRM_OMUZ
git checkout -b feature/mentor
dotnet ef database update -p Infrastructure -s WebAPI   # ё танҳо: dotnet run --project WebAPI
```

Агар PostgreSQL-и шумо порт ё пароли дигар дошта бошад (на `5432` / `postgres`) — `appsettings.json`-ро **тағйир надиҳед**, user-secrets истифода баред (дар компютери шумо мемонад, ба GitHub намеравад):
```bash
cd WebAPI
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=ПОРТ;Database=education_crm;Username=postgres;Password=ПАРОЛ"
```

DTO ва Validator-ҳоеро, ки соати 09:15–10:00 навиштед, ба ҳамин branch нусха кунед.

### 8.4 Дар давоми рӯз — ҳар нафар (мисол: **Hikmat**)

**Ҳар вақте ки як қисм тайёр шуд:**
```bash
git add .
git commit -m "feat(mentor): add Mentor CRUD"
git push origin feature/mentor
```
(Ҳар 30–60 дақиқа push кунед, то код гум нашавад.)

**Пеш аз Pull Request — main-ро ба branch-и худ оред:**
```bash
git checkout main
git pull origin main
git checkout feature/mentor
git merge main
dotnet build                       # бояд бе хато бошад!
git push origin feature/mentor
```

**✅ Вақте ки модул тайёр аст:**
1. GitHub → **Pull requests → New pull request**
2. `base: main` ← `compare: feature/mentor`
3. Сарлавҳа: `Mentor module (CRUD + statistics)`
4. **Reviewers:** Muhammad
5. Дар Telegram: «Muhammad, PR-и Mentor тайёр аст»
6. Агар Muhammad шарҳ навишт — дуруст кунед, commit ва push кунед (PR худаш нав мешавад).
7. Баъди merge — модули навбатиро сар кунед:
   ```bash
   git checkout main
   git pull origin main
   git checkout -b feature/attendance
   ```

### 8.5 Формати commit

```
feat(student): add search by phone
fix(payment): debtor calculation bug
refactor(group): move validation to service
docs: update TZ
```
`feat` — чизи нав, `fix` — ислоҳи хато, `refactor` — тоза кардани код, `docs` — ҳуҷҷат.

### 8.6 Агар конфликт шуд (conflict)

Ҳангоми `git merge main` метавонад чунин бошад:
```
<<<<<<< HEAD
код-и шумо
=======
код аз main
>>>>>>> main
```
1. Файлро дар Visual Studio / Rider кушоед.
2. Ҳардуро нигоҳ доред (агар ҳарду лозим бошанд), аломатҳои `<<<<`, `====`, `>>>>`-ро нест кунед.
3. ```bash
   git add .
   git commit -m "merge main into feature/mentor"
   git push origin feature/mentor
   ```
4. Агар намедонед — **ба Muhammad навишта, ҳеҷ чизро нест накунед!**

Агар ҳама қоидаҳои қисми 7-ро риоя кунанд (файлҳои худ, Program.cs не, Migration не), конфликт қариб намешавад.

### 8.7 Қоидаҳои GitHub

| ✅ Кунед | ❌ Накунед |
|---|---|
| Пеш аз PR `git merge main` ва `dotnet build` | Мустақим ба `main` push (баъди setup) |
| Ҳар 30–60 дақиқа `git push` | `git push --force` |
| Commit-ҳои хурд ва бисёр | Як commit-и калон дар охири рӯз |
| Фақат дар файлҳои худ кор кунед | Файлҳои дигаронро тағйир додан |
| `bin/` ва `obj/` дар `.gitignore` | Парол дар `appsettings.json` push кардан |
| Порт, парол, почта — дар `dotnet user-secrets` | `appsettings.json`-ро барои худ тағйир додан ва push кардан |

### 8.8 Тартиби merge (муҳим!)

Модулҳо ба ҳам вобастаанд, барои ҳамин Muhammad онҳоро бо ҳамин тартиб merge мекунад:

```
Даври 1 (то 13:00)
1. setup                    (Muhammad)          ~10:00
2. feature/course           (Saad)
3. feature/mentor           (Hikmat)
4. feature/student          (Abduvali)
5. feature/group            (Muhammad Ismatov)  ← ба Course ва Mentor вобаста
6. feature/auth             (Muhammad)
7. feature/student-group    (Muhammad Ismatov)  ← ба Student ва Group вобаста

Даври 2 (то 17:30)
8. feature/lead             (Abduvali)
9. feature/payment          (Saad)              ← ба StudentGroup вобаста
10. feature/attendance      (Hikmat)            ← ба StudentGroup вобаста
11. feature/seed            (Muhammad)          ← фақат нақшҳо + admin
12. feature/dashboard       (Muhammad Ismatov)  ← ба ҳама вобаста
```

Азбаски ҳамаи Entity-ҳо аз аввал ҳастанд, ҳар branch алоҳида build мешавад — тартиб фақат барои санҷиши якҷоя муҳим аст.

---

## 9. Ҷадвали вақт (1 рӯз: 09:00–19:30)

| Вақт | Muhammad 👑 | Abduvali | Saad | Muhammad Ismatov | Hikmat |
|---|---|---|---|---|---|
| **09:00–09:15** | Ҳама якҷо: ТЗ-ро мехонанд, даъватро қабул мекунанд, насбҳоро месанҷанд | ← | ← | ← | ← |
| **09:15–10:00** | Setup → push → «clone кунед!» | DTO + Validator-ҳои Student | DTO + Validator-ҳои Course | DTO + Validator-ҳои Group | DTO + Validator-ҳои Mentor |
| **10:00–11:30** | Auth: Login, Register, JWT | Student: Repository, Service, Controller | Course: Repository, Service, Controller | Group: CRUD + санҷишҳо | Mentor: CRUD + ҷустуҷӯ |
| **11:30–12:30** | Auth тамом → PR, review-и PR-ҳо | Student тамом → **PR** | Course → **PR**, оғози DTO-и Payment | Group: ҷадвал, конфликт → **PR** | Mentor: омор → **PR** |
| **12:30–13:00** | Merge-и даври 1 (8.8) | Оғози Lead | Оғози Payment | StudentGroup → **PR** | Оғози Attendance |
| **13:00–13:30** | 🍽 Хӯроки нисфирӯзӣ | 🍽 | 🍽 | 🍽 | 🍽 |
| **13:30–16:30** | Review, ёрӣ ба дигарон | Lead + табдил ба донишҷӯ | Payment + қарздорҳо | Dashboard (бо маълумоти тестӣ) | Attendance (якбора + фоиз) |
| **16:30–17:30** | Merge-и даври 2 | Профили донишҷӯ → **PR** | Даромад → **PR** | Dashboard → **PR** | Attendance → **PR** |
| **17:30–18:30** | Санҷиши пурра дар Swagger | Ислоҳи хатоҳо | Ислоҳи хатоҳо | Ислоҳи хатоҳо | Ислоҳи хатоҳо |
| **18:30–19:00** | Checklist (қисми 11) | Тайёрии ҳимоя | Тайёрии ҳимоя | Тайёрии ҳимоя | Тайёрии ҳимоя |
| **19:00–19:30** | 🎤 Репетитсияи ҳимоя (қисми 10) | ← | ← | ← | ← |

**Ҷаласаи кӯтоҳ (5 дақиқа):** соати **11:30**, **14:30** ва **17:30**:
1. Чӣ кардам?
2. Чӣ мекунам?
3. Дар куҷо мондам?

**Агар вақт намерасад** — бо ҳамин тартиб бурида мешавад: профили донишҷӯ → омори устод → даромади солона → санҷиши якхӯрии ҷадвал. Login, CRUD-ҳо, StudentGroup, пардохт, қарздорҳо, давомот ва Dashboard — ҳатмӣ.

---

## 10. Тайёрӣ ба ҳимоя (Presentation)

- Маълумоти пешфарз нест (фақат `admin`). Пеш аз ҳимоя маълумоти тестиро тавассути Swagger ворид кунед: 3 курс, 3 устод (логинҳоро admin тавассути `POST /api/auth/register` бо нақши `Mentor` месозад, баъд `Mentor.UserId`), 5 гурӯҳ, ~20 донишҷӯ, лидҳо, пардохтҳо (қисме қарздор) ва давомот.
- Ҳар нафар **қисми худро дар Swagger** нишон медиҳад (3–4 дақиқа).
- Тартиби нишон додан (ҳамчун як ҳикоя):
  1. **Muhammad** — сохтори лоиҳа, Identity, Login, JWT, нақшҳо; корбари нав месозад → мактуб ба почта меояд (BackgroundService); фронтенд ба API пайваст (CORS)
  2. **Saad** — курс месозад
  3. **Hikmat** — устод месозад
  4. **Muhammad Ismatov** — гурӯҳ месозад (курс + устод + рӯзҳо) ва нишон медиҳад, ки утоқи банд хато медиҳад
  5. **Abduvali** — лид → донишҷӯ табдил медиҳад
  6. **Muhammad Ismatov** — донишҷӯро ба гурӯҳ илова мекунад
  7. **Saad** — пардохт мегирад, қарздорҳоро нишон медиҳад
  8. **Hikmat** — бо логини устод давомот мегирад
  9. **Muhammad Ismatov** — Dashboard бо ҳамаи омор
- Ҳар кас бояд тавонад шарҳ диҳад: Entity → Repository → Service → Controller дар модули худаш чӣ тавр кор мекунад.

---

## 11. Рӯйхати санҷиш (Checklist) пеш аз супоридан

- [ ] Лоиҳа бе хато build мешавад
- [ ] `dotnet ef database update` кор мекунад
- [ ] Swagger кушода мешавад, тугмаи Authorize кор мекунад
- [ ] Login бо `admin` / `admin123` кор мекунад (ва бо email `admin@educrm.tj`)
- [ ] Баъди `POST /api/auth/register` ба почта мактуб меравад (дар лог: `📧 Мактуб ба почта фиристода шуд`)
- [ ] Forgot → reset password кор мекунад
- [ ] Баъди 5 пароли нодуруст корбар 5 дақиқа қуфл мешавад; корбари баста (`IsActive = false`) ворид шуда наметавонад
- [ ] Фронтенд аз `localhost:5173` бе хатои CORS ба API дархост мефиристад
- [ ] Рӯйхати курсҳо кэш мешавад ва баъди тағйирот нав мешавад
- [ ] Ҳамаи ҷавобҳо дар шакли `GenericResponse` (`success, data, message, errors, code`)
- [ ] Ҳамаи CRUD-ҳо кор мекунанд
- [ ] Нақшҳо кор мекунанд: бе токен → 401, нақши нодуруст → 403 (Mentor пардохтро намебинад, гурӯҳҳои бегонаро намебинад)
- [ ] Донишҷӯро ба гурӯҳи пур илова кардан намешавад
- [ ] Ду гурӯҳ дар як утоқ ва як вақт сохта намешавад
- [ ] Қарздорҳо дуруст ҳисоб мешаванд
- [ ] Давомот барои гурӯҳ якбора гирифта мешавад ва ду бор сабт намешавад
- [ ] Dashboard рақамҳои дуруст нишон медиҳад
- [ ] Ҳамаи branch-ҳо ба `main` merge шудаанд

---

## 12. 🤖 Кор бо Claude Code

Claude Code код менависад, вале **шумо масъулед** — ҳар қадамро build кунед, дар Swagger санҷед ва кодро хонед. Агар чизе нафаҳмидед — аз Claude пурсед: «ин кодро шарҳ деҳ».

### 12.1 Матни `CLAUDE.md`

`CLAUDE.md` дар репозиторий нест. Агар Claude Code истифода баред — дар решаи лоиҳа (паҳлуи `EducationCRM.slnx`) файли `CLAUDE.md` созед ва ин матнро гузоред. Он дар `.gitignore` аст, ба GitHub намеравад.

```markdown
# CRM_OMUZ — Education CRM (хакатон 1 рӯз)

ASP.NET Core Web API (.NET 10), EF Core + PostgreSQL (Npgsql), ASP.NET Core Identity + JWT, Swagger,
FluentValidation, IMemoryCache, BackgroundService (почта бо MailKit), CORS.
Clean Architecture: Domain, Application, Infrastructure, WebAPI. ТЗ: docs/Education_CRM_TZ.md.
Дастаи мо C# меомӯзад — коди содда нависед ва ҷойҳои мураккабро кӯтоҳ шарҳ диҳед.

## Қоидаҳо
- Domain/ (Entity, Enum, Constants), Infrastructure/Data/ (AppDbContext, Configurations, Seed), Infrastructure/Migrations,
  Infrastructure/Auth, Infrastructure/Email, WebAPI/Program.cs, WebAPI/Extensions/CoreExtensions.cs,
  Application/Common/ — ФАҚАТ Team Lead. Тағйир надиҳед. Агар майдони нав лозим бошад — бас кунед ва ба ман гӯед.
  Migration насозед.
- Ҳар модул мисли модули Auth/Users: Application/DTOs/<Модул> (+ <Модул>Filter : PagedFilter) →
  Application/Validators/<Модул> → Application/Interfaces/I<Модул>Repository, I<Модул>Service →
  Application/Services/<Модул>Service → Infrastructure/Repositories/<Модул>Repository →
  WebAPI/Controllers/<Модулҳо>Controller (мерос аз BaseController).
- Регистратсия фақат дар WebAPI/Extensions/<Модул>Module.cs-и худ.
- Service ҳамеша Task<GenericResponse<T>> ё Task<PagedResponse<T>> бармегардонад:
  GenericResponse<T>.Ok(dto) / .Ok(dto, "...", 201) / .Fail("паём бо тоҷикӣ", 404). Exception напартоед.
- Controller тунук: return Result(await _service.XxxAsync(...));  Entity-ро аз Controller барнагардонед — фақат DTO.
- Ҳар Controller: [Route("api/[controller]")], мерос аз BaseController. Номи Controller ба ҷамъ (CoursesController → /api/courses).
- Pagination: филтр (Where, агар қимат бошад) → CountAsync → OrderBy → Skip/Take → ToListAsync → PagedResponse<T>.Create(...).
- Validator-ҳо (FluentValidation) худкор тавассути ValidationFilter кор мекунанд. Ба ҳар қоида .WithMessage("...") бо тоҷикӣ.
- Нақшҳо: [Authorize(Roles = Roles.AdminOrManager)] (Domain/Constants/Roles.cs). UserId: User.GetUserId().
- Кэш — фақат IMemoryCache, калидҳо аз Application/Common/CacheKeys.cs. Баъди Create/Update/Delete — _cache.Remove(калид).
  Пардохт, қарздор, давомотро кэш накунед.
- Почта: IEmailQueue.EnqueueAsync(...). Корбаронро фақат бо UserManager тағйир диҳед.
- Конструктор — primary constructor: `public class CourseService(ICourseRepository repository) : ICourseService`
  ва поён майдон: `private readonly ICourseRepository _repository = repository;`
- LINQ — фақат method syntax (.Where, .Select, .Join, .GroupBy). Query syntax (from ... in ... select) истифода набаред.
- Ҳамаи методҳо async. Вақт: DateTime.UtcNow. Сана: DateOnly. Соат: TimeOnly. Payment.ForMonth: "yyyy-MM".
- Маълумоти модули дигарро дар Repository-и худ хондан мумкин, тағйир додан — не.
- Баъди ҳар қадам: dotnet build.
```

### 12.2 Промпти намунавӣ (ҳар кас номи модули худро мегузорад)

```text
CLAUDE.md-ро хон (агар набошад — матнаш дар ТЗ, қисми 12.1). Ман модули Course-ро месозам (ТЗ, қисми 5, банди 2).
Entity Course аллакай ҳаст, онро тағйир надеҳ. Модули Auth/Users-ро ҳамчун намуна бин
(AuthService, UserService, UserRepository, UsersController, AuthModule).

1. Application/DTOs/Course: CreateCourseDto, UpdateCourseDto, GetCourseDto, CourseFilter : PagedFilter + FluentValidation.
2. ICourseRepository/CourseRepository: GetPaged (search, isActive, pageNumber, pageSize), GetById, Add, Update, Delete.
3. ICourseService/CourseService: ҳамеша GenericResponse/PagedResponse бармегардонад; санҷишҳо (курси дорои гурӯҳро
   нест кардан намешавад, номи такрорӣ → 409). Рӯйхат ва GetById бо IMemoryCache (CacheKeys.CoursesAll, CacheKeys.Course(id)),
   баъди Create/Update/Delete — _cache.Remove.
4. CoursesController : BaseController, [Route("api/[controller]")],
   роутҳо: <API-и худро аз ТЗ ин ҷо гузоред>. [Authorize(Roles = Roles.AdminOrManager)] барои тағйирот.
5. Регистратсия дар WebAPI/Extensions/CourseModule.cs.

Аввал нақша нишон деҳ, баъд қадам ба қадам навис ва баъди ҳар қадам dotnet build кун.
```

---

## 13. 🌐 Пайвасти фронтенд (CORS)

Фронтенд (React / Vue / Angular) дар порти дигар кор мекунад, масалан `http://localhost:5173`, backend — `http://localhost:5207`. Порт дигар = **origin** дигар, ва браузер ҷавобро ба JavaScript **намедиҳад**, агар сервер иҷозат надиҳад. Ин иҷозат — **CORS**. (Postman ва Swagger браузер нестанд, барои ҳамин дар онҳо хато нест.)

**Дар backend аллакай ҳаст** (`WebAPI/Extensions/CoreExtensions.cs` → `AddFrontendCors`):
```csharp
services.AddCors(o => o.AddPolicy("Frontend", policy =>
    policy.WithOrigins(origins)            // аз appsettings.json → Cors:AllowedOrigins
          .AllowAnyHeader()                // Authorization, Content-Type
          .AllowAnyMethod()                // GET, POST, PUT, PATCH, DELETE
          .SetPreflightMaxAge(TimeSpan.FromMinutes(10))));

// Program.cs — тартиб муҳим:
app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
```

```json
"Cors": {
  "AllowedOrigins": [ "http://localhost:3000", "http://localhost:5173", "http://localhost:4200", "http://127.0.0.1:5500" ]
}
```
- Агар фронтенд дар порти дигар бошад — суроғаро ба `AllowedOrigins` илова кунед (**бе `/` дар охир**).
- Токен дар header-и `Authorization: Bearer ...` меравад (на cookie) — `AllowCredentials` лозим нест.
- Хатоҳои 401 / 403 / 500 ҳам header-и CORS доранд — фронтенд паёми хаторо мехонад, на «CORS error».

**Дар фронтенд** — файли тайёр: `docs/frontend/api.js` (axios):
```js
// .env:  VITE_API_URL=http://localhost:5207/api
const api = axios.create({ baseURL: import.meta.env.VITE_API_URL });
api.interceptors.request.use(c => {                      // токенро ба ҳар дархост илова мекунад
  const t = localStorage.getItem("token");
  if (t) c.headers.Authorization = `Bearer ${t}`;
  return c;
});
api.interceptors.response.use(r => r.data, e => Promise.reject(e.response?.data));   // ҳамеша GenericResponse

const res = await api.post("/auth/login", { userName: "admin", password: "admin123" });
localStorage.setItem("token", res.data.token);
```
Шакли ҳар ҷавоб: `{ "success": true, "data": ..., "message": "...", "errors": [], "code": 200 }`; рӯйхатҳо иловатан `pageNumber, pageSize, totalRecords, totalPages` доранд.

---

## 14. 📚 Лекцияҳо → дар лоиҳа

| № | Лекция | Дар лоиҳа куҷост |
|---|---|---|
| 1 | EF Core basics | `AppDbContext`, `DbSet`-ҳо, migration, `AsNoTracking` дар Repository-ҳо |
| 2 | Entity relationships | 1-to-many (Course→Group), many-to-many (Student↔Group тавассути StudentGroup), 1-to-0..1 (AppUser→Mentor) |
| 3 | Configuration | `Infrastructure/Data/Configurations` — Fluent API, як Entity = як класс, `ApplyConfigurationsFromAssembly` |
| 4 | LINQ basics | Филтр, ҷустуҷӯ, `OrderBy`, `Select` ба DTO дар ҳар Repository |
| 5 | Joining in LINQ | `UserRepository` — `.Join(...)` AspNetUserRoles бо AspNetRoles (method syntax), профили донишҷӯ, қарздорҳо |
| 6 | Generic Response, Pagination, Filtering | `GenericResponse<T>`, `PagedResponse<T>`, `PagedFilter`, `BaseController.Result(...)` |
| 7 | Authentication vs Authorization | JWT (`IJwtTokenService`), `ClockSkew = 0`, 401 vs 403, `UseAuthentication` → `UseAuthorization` |
| 8 | ASP.NET Core Identity | `AppUser : IdentityUser<int>`, `IdentityDbContext`, `UserManager`, `SignInManager` |
| 9 | Extended Identity Features | `IEmailSender` (MailKit, SMTP), forgot / reset password бо token |
| 10 | Role-Based Authorization | `RoleManager`, `AddToRoleAsync`, нақш дар JWT, `[Authorize(Roles = ...)]` |
| 11 | Caching strategies | `IMemoryCache`: курсҳо, Dashboard, `UserService` — `GetOrCreateAsync` + `Remove` ҳангоми тағйирот |
| 12 | CORS & API Versioning | Сиёсати `Frontend` (қисми 13). Versioning истифода намешавад — дар хакатон версияи дуюм лозим нест, роутҳо содда: `/api/...` |
| 13 | Background tasks | `EmailSenderWorker : BackgroundService` + `IServiceScopeFactory` — мактуб баъди регистратсия |

---

**Муваффақ бошед, бародарон! 💪🚀**
