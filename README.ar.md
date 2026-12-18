# NileWings — نظام خطوط طيران داخلي

نظام حجز كامل لشركة طيران داخلية مصرية: عرض الرحلات، اختيار المقعد، تسعير حسب المسافة،
برنامج نقاط مكافآت بمستويات، ولوحة إدارة.

مبني حسب المواصفات (30 صفحة): **ASP.NET Core 10** وواجهة ويب React، و**من غير قاعدة بيانات**.

> ## طبقة قاعدة البيانات مش موجودة في النسخة دي — وده مقصود
>
> مفيش Entity Framework Core، ولا `DbContext`، ولا Migrations، ولا Connection String، ولا بيانات
> مبدئية. كل حاجة ليها علاقة بقاعدة البيانات اتشالت بالقصد: **قاعدة البيانات مسؤولية حد تاني في
> الفريق** وهو اللي بيبنيها. مفيش أي حتة هنا بتقرأ أو بتكتب في قاعدة بيانات، ومفيش أي حتة بتنشئ جداول.
>
> التطبيق بيتكلم مع واجهة واحدة اسمها `INileWingsStore`. دلوقتي الواجهة دي متحققة بـ `InMemoryStore`،
> وهو بديل فاضي **مفيهوش أي بيانات خالص**: مفيش مطارات، ولا رحلات، ولا مستخدمين، ولا قواعد تسعير.
> فالـ API بيقوم عادي وكل الشاشات بتفتح، لكن أي قائمة بترجع فاضية لحد ما طبقة البيانات الحقيقية
> تتوصل. ده متوقع، مش عطل.
>
> **مكان التركيب:** اعمل Implementation لـ `INileWingsStore` (العقد تحت)، وبعدين غيّر سطر واحد في
> `src/NileWings.Infrastructure/DependencyInjection.cs` عشان تسجّل الـ Implementation بتاعك بدل
> `InMemoryStore`.

---

## اللي موجود دلوقتي

| الجزء | الحالة |
| --- | --- |
| عرض الرحلات وتقويم الأسعار والفلاتر | الكود شغال، محتاج بيانات رحلات |
| التسعير حسب المسافة (Haversine + الموسم + الطلب + نوع الراكب + الضرائب) | الكود شغال، محتاج بيانات قواعد التسعير |
| خريطة المقاعد مع حجز مؤقت 15 دقيقة | الكود شغال، محتاج بيانات مقاعد |
| الحجز والدفع المحاكي و PNR والتذاكر | الكود شغال، محتاج بيانات رحلات ومستخدمين |
| تذكرة PDF بكود QR | شغال |
| الإلغاء والاسترداد حسب السياسة | الكود شغال، محتاج بيانات سياسات الاسترداد |
| النقاط: الكسب والمستويات والاستبدال والانتهاء (FIFO) والدفتر | الكود شغال، محتاج بيانات المستويات |
| لوحة الإدارة: المؤشرات وقواعد التسعير ومحاكي السعر والتقارير | الـ API شغال، محتاج بيانات |
| تسجيل الدخول JWT + Refresh Tokens + الأدوار | شغال، محتاج حسابات |
| واجهة الويب (React) | الـ 12 شاشة بالتصميم، شغالة على بيانات الموك بتاعتها |
| قاعدة البيانات | **مش موجودة بالقصد** — شوف فوق |
| بوابة دفع حقيقية، بريد، SMS | وهمي خلف واجهات جاهزة للتبديل |

## المتطلبات

- **.NET 10 SDK** (10.0.4xx). اتأكد بالأمر `dotnet --version`.
- Node.js 20+ لو هتشغل واجهة الويب.
- مفيش أي حاجة تانية. مفيش سيرفر قاعدة بيانات تثبته، ومفيش قاعدة بيانات توجّه الكود عليها.

## تشغيل الـ API

```bash
cd src/NileWings.Api
dotnet run
```

- الـ API على <http://localhost:5080>
- توثيق الـ API التفاعلي على <http://localhost:5080/docs>
- فحص الحالة على <http://localhost:5080/api/health> بيرجع `{"status":"ok"}`

التشغيل فوري: مفيش Schema تتعمل ومفيش حاجة تتزرع. اللوج بيقول
`Data store: in-memory placeholder, no database and no data`.

### إيه اللي بيرد دلوقتي من غير بيانات

| المسار | النتيجة |
| --- | --- |
| `GET /api/health` | 200 |
| `GET /api/airports` و `/api/routes/popular` | قائمة فاضية |
| `GET /api/flights/search` و `/api/flights/{id}` | 404، مفيش خط ولا رحلة |
| `POST /api/auth/login` | 401، مفيش حسابات |
| `POST /api/auth/register` | الحساب بيتعمل، وبعدين الطلب بيفشل عند خطوة حساب النقاط لأن مفيش مستويات نقاط |
| `GET /api/pricing/*` وخريطة المقاعد والحجوزات | بتفشل أو بترجع فاضي: محتاجة بيانات أساسية |

مفيش أي حاجة من دي متعالجة بالكود بشكل مصطنع. أول ما الـ Store يرجّع بيانات حقيقية، المسارات دي
بترد طبيعي — منطق التطبيق زي ما هو من النسخة اللي كان فيها قاعدة بيانات.

## تشغيل واجهة الويب

```bash
cd web
npm install
npm run dev      # http://localhost:5173
npm run build    # نسخة الإنتاج في web/dist
```

الشاشات الـ 12 على `/auth/signin`، `/auth/register`، `/`، `/routes/popular`، `/flights/search`،
`/booking/seat-map`، `/booking/checkout`، `/tickets/K7P2QX/boarding-pass`، `/account/trips`،
`/account/profile`، `/loyalty/rewards-ledger`، `/admin/operations/dashboard`. بتقرأ من
`web/src/mock/data.ts` ومبتنادي الـ API خالص، فالتصميم بيتعرض كامل لوحده.
`web/DESIGN-NOTES.md` فيه اللي الـ API محتاجه قبل ما ياخد مكان الملف ده.

## عقد الـ Store

`src/NileWings.Application/Abstractions/INileWingsStore.cs` هو الحاجة الوحيدة اللي طبقة التطبيق
بتعرفها عن التخزين:

```csharp
public interface INileWingsStore
{
    IQueryable<ApplicationUser> Users { get; }
    IQueryable<Airport> Airports { get; }
    IQueryable<Route> Routes { get; }
    IQueryable<Aircraft> Aircraft { get; }
    IQueryable<Seat> Seats { get; }
    IQueryable<Flight> Flights { get; }
    IQueryable<FlightSeat> FlightSeats { get; }
    IQueryable<Booking> Bookings { get; }
    IQueryable<Passenger> Passengers { get; }
    IQueryable<Ticket> Tickets { get; }
    IQueryable<Payment> Payments { get; }
    IQueryable<LoyaltyTier> LoyaltyTiers { get; }
    IQueryable<LoyaltyAccount> LoyaltyAccounts { get; }
    IQueryable<PointTransaction> PointTransactions { get; }
    IQueryable<PricingRule> PricingRules { get; }
    IQueryable<SeasonalMultiplier> SeasonalMultipliers { get; }
    IQueryable<DemandTier> DemandTiers { get; }
    IQueryable<PassengerDiscount> PassengerDiscounts { get; }
    IQueryable<TaxRule> TaxRules { get; }
    IQueryable<CancellationPolicy> CancellationPolicies { get; }
    IQueryable<Notification> Notifications { get; }
    IQueryable<RefreshToken> RefreshTokens { get; }
    IQueryable<AuditLog> AuditLogs { get; }

    void Add<T>(T entity) where T : class;
    void AddRange<T>(IEnumerable<T> entities) where T : class;
    void Remove<T>(T entity) where T : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<int> UpdateFlightSeatsAsync(
        Func<FlightSeat, bool> match,
        Action<FlightSeat> update,
        CancellationToken cancellationToken = default);
}
```

اللي أي Implementation لازم يعمله:

1. **يرجّع الـ Sets كـ Queryable.** لو هتستخدم `DbContext`، رجّع خصائص `DbSet<T>` على طول:
   `DbSet<T>` هو نفسه `IQueryable<T>`، فالواجهة بتركب على EF Core من غير أي Adapter.
2. **يولّد المفاتيح عند `Add`.** الصفوف بتتعمل و `Id == 0` (أو `Guid.Empty` للمستخدمين)، وبتتقري
   بعد كده من الـ Navigation Properties، فلازم المفتاح يكون موجود قبل النداء اللي بعده.
3. **يملأ الـ Navigation Properties.** الخدمات مبقتش فيها `Include` بتاعة EF — بتقرأ
   `booking.Flight.Route.Origin.Code` و `flight.Seats` و `account.Tier` و `user.Loyalty` على طول.
   فالـ Store لازم يخلي المراجع دي متعبّية: يا Eager Loading، يا Lazy Loading Proxies في EF Core.
   **دي أهم خطوة عند رجوع قاعدة البيانات.**
4. **يخلي `UpdateFlightSeatsAsync` ذرّية.** دي الحماية من الحجز المزدوج. حوّلها لجملة شرطية واحدة،
   مثلاً `UPDATE FlightSeats SET Status = @next, HeldByUserId = @user, HeldUntilUtc = @until
   WHERE Id = @id AND FlightId = @flight AND Status = 'Available'`، وارجّع عدد الصفوف المتأثرة.
   كده اتنين بيحجزوا نفس المقعد في نفس اللحظة مستحيل الاتنين يكسبوا.
5. **يلف إنشاء الحجز في Transaction.** التطبيق بيحجز المقاعد، وبيضيف الحجز والركاب والتذاكر،
   وبيستبدل نقاط. النسخة القديمة كانت بتلف ده كله في `BeginTransaction`؛ البديل اللي في الذاكرة
   مبيقدرش، فالحذف اتشال من `BookingService.CreateAsync`. رجّع الـ Transaction على مستوى الـ Store
   أو الـ Unit of Work.
6. **يخزّن هاش الباسورد.** `ApplicationUser.PasswordHash` بيتكتب بـ
   `PasswordHasher<ApplicationUser>`؛ فجدول المستخدمين محتاج عمود ليه، وكمان `Email` و `Roles` و
   `FullName` و `PhoneNumber` و `IsActive` و `CreatedAt` و `PreferredLanguage` و `DateOfBirth` و
   `NationalId`. و`Roles` قائمة `List<string>` على المستخدم، مش جدول أدوار.

مفيش أي حاجة تانية في الكود بتذكر Provider أو Connection String أو Schema.

## هيكل المشروع

```
NileWings/
├─ NileWings.sln / NileWings.slnx
├─ src/
│  ├─ NileWings.Domain/          الكيانات والـ Enums و GeoMath و FareMath و LoyaltyRules (بدون أي اعتماديات)
│  ├─ NileWings.Application/     الـ DTOs والخدمات و INileWingsStore — نقطة التوصيل
│  ├─ NileWings.Infrastructure/  بديل InMemoryStore والمصادقة و JWT و PDF والدفع المحاكي
│  └─ NileWings.Api/             الـ Controllers والـ Middleware و Program.cs
├─ tests/NileWings.UnitTests/    33 اختبار: المسافات، معادلة السعر، شرائح الطلب، النقاط
├─ web/                          واجهة React (Vite و Tailwind)
├─ Dockerfile · docker-compose.yml
```

الاعتماديات جوه لبرّه: `Api → Infrastructure → Application → Domain`. طبقة الـ Domain مفيهاش أي
Package Reference. و`InMemoryStore` في Infrastructure وهو الكلاس الوحيد اللي بيعمل Implementation
للواجهة؛ امسحه أول ما طبقة بياناتك تجهز.

## قواعد الفلوس

سعر الراكب الواحد:

```
max(BaseFee + km x RatePerKm, MinFare) x SeasonMultiplier x DemandMultiplier x PassengerFactor
+ 14% ضريبة قيمة مضافة + 60 جنيه رسوم مطار
- خصم النقاط (100 نقطة = 10 جنيه، بحد أقصى 30% من السعر)
```

| الإعداد | اقتصادي | أعمال |
| --- | --- | --- |
| الرسم الأساسي | 250 جنيه | 600 جنيه |
| سعر الكيلومتر | 1.40 جنيه | 2.60 جنيه |
| الحد الأدنى | 450 جنيه | 1,200 جنيه |

مضاعف الطلب حسب نسبة الإشغال: أقل من 50% ×1.00 · من 50 لـ 70% ×1.10 · من 71 لـ 90% ×1.25 ·
أكتر من 90% ×1.50. معامل الراكب: بالغ 1.00 · طفل 0.75 · رضيع 0.10 (بدون مقعد).
كل قيمة دي صف في الـ Store وبتتعدل من شاشات الإدارة من غير إعادة نشر.

**العميل مبعتش سعر أبداً.** `POST /api/pricing/quote` وإنشاء الحجز بيعيدوا حساب السعر على السيرفر
من القواعد المخزنة.

النقاط: `floor(km x 0.5 x cabinFactor x tierMultiplier)` نقطة لكل راكب. المستويات: أزرق 0 ·
فضي 5,000 · ذهبي 15,000 · بلاتيني 30,000 نقطة طول العمر، بمضاعفات 1.00 / 1.25 / 1.50 / 2.00.
النقاط بتنتهي بعد 24 شهر، الأقدم الأول، والرصيد دفتر حركات — مبيتعدلش مباشرة.

## دورة حياة الحجز

```
Pending --pay--> Confirmed --check-in--> CheckedIn --الرحلة توصل--> Completed
   |                 |
   | مهلة 15 دقيقة   +--cancel--> Cancelled (استرداد حسب السياسة)
   +--> Expired
```

حجز المقعد المؤقت 15 دقيقة. الحجز المؤقت والحجز النهائي بيمسكوا المقعد بتحديث شرطي واحد، فلو اتنين
دوسوا على نفس المقعد في نفس اللحظة واحد بس بيكسب والتاني بيتبعتله يختار غيره. الاسترداد: أكتر من
72 ساعة قبل الإقلاع 90%، من 24 لـ 72 ساعة 50%، أقل من 24 ساعة 0%؛ والنقاط المستخدمة بترجع كاملة.

## الـ API

التوثيق التفاعلي الكامل على `/docs`. أهم المسارات:

| الطريقة | المسار | مين |
| --- | --- | --- |
| POST | `/api/auth/register`، `/api/auth/login`، `/api/auth/refresh` | عام |
| GET | `/api/airports`، `/api/routes/popular` | عام |
| GET | `/api/flights/search?from=CAI&to=ASW&date=2027-01-12&cabin=Economy&pax=1` | عام |
| GET | `/api/flights/{id}/seats` | عام |
| POST | `/api/pricing/quote` | عام |
| POST/DELETE | `/api/flights/{id}/seats/{seatId}/hold` | عميل |
| POST | `/api/bookings`، `/api/bookings/{pnr}/pay`، `/{pnr}/cancel`، `/{pnr}/check-in` | عميل |
| GET | `/api/bookings/my`، `/api/bookings/{pnr}`، `/api/bookings/{pnr}/ticket.pdf` | عميل |
| GET | `/api/loyalty/me`، `/api/loyalty/me/transactions` | عميل |
| GET | `/api/admin/dashboard`، `/api/admin/reports/revenue`، `/api/admin/reports/load-factor` | أدمن، موظف |
| GET/POST/PUT | `/api/admin/pricing-rules`، `/seasons`، `/demand-tiers`، `/taxes` | أدمن |

ابعت `Idempotency-Key` مع الدفع عشان الدوسة المزدوجة متخصمش مرتين.

## الاختبارات

```bash
dotnet test NileWings.sln
```

33 اختبار بيغطوا مسافات Haversine مقابل جدول المواصفات، ومثال السعر المحسوب
(1,351.46 + ضرائب - 80 = 1,520.66 جنيه)، وقواعد الحد الأدنى ومعامل الراكب، وسقف الـ 30% للنقاط،
وشرائح الطلب، وتحديد المستوى. كلها دوال نقية ومحتاجةش أي Store.

## Docker

```bash
docker compose up --build
```

ملف الـ Compose بيشغل الـ API لوحده. مفيش خدمة قاعدة بيانات فيه، وده بالقصد.

> مسار الـ Docker مكتوب بس **ماتجربش** على الجهاز اللي اتبنى عليه (مفيش Docker هناك).
> اعتبره غير مختبر لحد ما تجربه مرة.

## اختلافات مقصودة عن المواصفات

| المواصفات | هنا | ليه |
| --- | --- | --- |
| EF Core + SQL Server | مفيش قاعدة بيانات خالص | قاعدة البيانات مسؤولية حد تاني في الفريق؛ النسخة دي ناحية الويب |
| Hangfire للمهام المجدولة | خدمة خلفية عادية | Package التخزين بتاعها محتاج قاعدة بيانات؛ السلوك (انتهاء الحجز المؤقت والنقاط) نفسه |
| اختبارات Testcontainers | اختبارات وحدة بس | الجهاز ده مفيش عليه Docker |
| QuestPDF + QRCoder للتذكرة | نفس الحاجة | شغال؛ الـ PDF حقيقي وفيه QR بيتقرأ |

## حدود معروفة

- الدفع محاكي. `IPaymentGateway` هو نقطة التبديل لبوابة حقيقية زي Paymob.
- البريد بيتسجل في اللوج ومبيتبعتش. `IEmailSender` هو نقطة التبديل لـ SMTP.
- `Jwt:Key` في `appsettings.json` قيمة تطوير مؤقتة. بدّلها بسر من متغيرات البيئة أو User Secrets
  قبل أي نشر حقيقي.
- واجهة الويب لسه بتقرأ من `web/src/mock/data.ts`؛ مش متوصلة بالـ API.
- من غير طبقة بيانات، القوائم ومسارات التسعير بترجع فاضي. شوف الجدول فوق.
