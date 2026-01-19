# Study Space Reservation System - DDD Lab

## Echipa
- Sepeciuc Beniamin Florin

## Domeniul Ales
Study Space Reservation

## Descriere
Study Space Reservation System este o aplicație de consolă dezvoltată în C# care permite gestionarea rezervărilor pentru spații de studiu (săli individuale, săli de grup) și echipamente (proiectoare, laptopuri, etc.) într-un mediu academic (bibliotecă/cămin studențesc).

## Bounded Contexts Identificate
**RESERVATION CONTEXT**: // Entity States - Ciclul de viață al rezervării
```bash
public static class Reservation
{
    public record UnvalidatedReservation(... ) : IReservation;    // Stare inițială
    public record ValidatedReservation(...) : IReservation;      // După validare
    public record PendingApprovalReservation(...) : IReservation; // Așteaptă aprobare
    public record ConfirmedReservation(...) : IReservation;      // Confirmată
    public record CheckedInReservation(...) : IReservation;      // Check-in efectuat
    public record CompletedReservation(...) : IReservation;      // Finalizată
    public record CancelledReservation(...) : IReservation;      // Anulată
    public record NoShowReservation(...) : IReservation;         // No-show
    public record InvalidReservation(...) : IReservation;        // Invalidă
}
```
**INVENTORY CONTEXT**:
```bash
// Entity States - Spațiu
public static class Space
{
    public record UnvalidatedSpace(...) : ISpace;
    public record ValidatedSpace(...) : ISpace;
    public record AvailableSpace(...) : ISpace;      // Disponibil pentru rezervare
    public record UnavailableSpace(...) : ISpace;    // Indisponibil (mentenanță)
    public record InvalidSpace(...) : ISpace;
}

// Entity States - Echipament
public static class Equipment
{
    public record UnvalidatedEquipment(...) : IEquipment;
    public record ValidatedEquipment(... ) : IEquipment;
    public record AvailableEquipment(...) : IEquipment;  // Disponibil
    public record ReservedEquipment(...) : IEquipment;   // Rezervat
    public record InvalidEquipment(...) : IEquipment;
}
```
**INVENTORY CONTEXT**:
```bash
// Entity States - User
public static class User
{
    public record UnvalidatedUser(... ) : IUser;
    public record ValidatedUser(...) : IUser;
    public record ActiveUser(...) : IUser;      // Poate face rezervări
    public record BlockedUser(...) : IUser;     // Blocat temporar
    public record InvalidUser(... ) : IUser;
}

// Statistici utilizator
public record UserStatistics(
    int TotalReservations,
    int CompletedReservations,
    int CancelledReservations,
    int NoShowCount,
    DateTime?  LastNoShowAt
) {
    public bool ShouldBeBlocked => NoShowCount >= 3;  // Regulă de business
}
```
**COMPLIANCE & ENFORCEMENT CONTEXT**:
```bash
// Entity States - Penalty
public static class Penalty
{
    public record UnvalidatedPenalty(...) : IPenalty;
    public record ValidatedPenalty(...) : IPenalty;
    public record ActivePenalty(...) : IPenalty;     // Penalizare activă
    public record ExpiredPenalty(...) : IPenalty;    // Penalizare expirată
    public record InvalidPenalty(...) : IPenalty;
}

// Reguli de rezervare
public record ReservationRule(
    SpaceType SpaceType,
    int MaxDurationMinutes,           // Individual:  120, Group: 240
    int?  RequiresApprovalAfterMinutes // > 120 min necesită aprobare
);
```
**SCHEDULING CONTEXT**:
```bash
// TimeSlot - verificare fereastră check-in
public bool IsWithinCheckInWindow(DateTime currentTime)
{
    var windowStart = StartTime.AddMinutes(-15);  // 15 min înainte
    var windowEnd = StartTime.AddMinutes(15);     // 15 min după
    return currentTime >= windowStart && currentTime <= windowEnd;
}

// INotificationRepository - programare remindere
Task ScheduleReminderAsync(
    UserId userId,
    ReservationId reservationId,
    NotificationType type,      // Reminder24Hours, Reminder1Hour
    string message,
    DateTime scheduledAt,       // Când să fie trimis
    NotificationChannel channel
);
```
**NOTIFICATION CONTEXT**:
```bash
// INotificationService - interfața de notificare
public interface INotificationService
{
    Task SendReservationConfirmationAsync(... );
    Task SendReservationCancellationAsync(...);
    Task SendReservationApprovalAsync(...);
    Task SendReservationRejectionAsync(...);
    Task SendReminderAsync(...);
    Task SendNoShowNotificationAsync(...);
    Task SendPenaltyNotificationAsync(... );
    Task SendPenaltyExpiredNotificationAsync(...);
    Task ProcessPendingNotificationsAsync();  // Procesează coada
}
```

## Event Storming Results

## Implementare

### Value Objects
- `1. UserId`: Identificator unic pentru utilizatori.
Încapsulează un Guid care identifică în mod unic un utilizator în sistem.
Validare: nu poate fi Guid.Empty sau null.
Metode: NewId(), TryParse(), Parse().
Localizare: Domain/ValueObjects/UserId.cs
- `2. SpaceId`: Identificator unic pentru spații de studiu.
Încapsulează un Guid care identifică în mod unic un spațiu (sală individuală sau de grup).
Validare: nu poate fi Guid.Empty sau null.
Metode: NewId(), TryParse(), Parse().
Localizare: Domain/ValueObjects/SpaceId.cs
- `3. EquipmentId`: Identificator unic pentru echipamente.
Încapsulează un Guid care identifică în mod unic un echipament (proiector, laptop, etc.).
Validare: nu poate fi Guid.Empty sau null.
Metode: NewId(), TryParse(), Parse().
Localizare: Domain/ValueObjects/EquipmentId.cs
- `4. ReservationId`: Identificator unic pentru rezervări.
Încapsulează un Guid care identifică în mod unic o rezervare în sistem.
Validare: nu poate fi Guid.Empty sau null.
Metode: NewId(), TryParse(), Parse().
Localizare: Domain/ValueObjects/ReservationId.cs
- `5. PenaltyId`: Identificator unic pentru penalizări.
Încapsulează un Guid care identifică în mod unic o penalizare aplicată unui utilizator.
Validare: nu poate fi Guid.Empty sau null.
Metode: NewId(), TryParse(), Parse().
Localizare: Domain/ValueObjects/PenaltyId.cs
- `6. EmailAddress`: Adresă de email validată.
Încapsulează un string reprezentând adresa de email a utilizatorului.
Validare: format valid de email (regex ^[^@\s]+@[^@\s]+\.[^@\s]+$).
Normalizare: convertește automat la lowercase.
Metode: TryParse(), Parse().
Localizare: Domain/ValueObjects/EmailAddress.cs
- `7. Duration`: Durată de timp validată.
Încapsulează numărul de minute pentru durata unei rezervări.
Validare: valoare pozitivă, maximum 480 minute (8 ore).
Proprietăți: Minutes, AsTimeSpan.
Metode: TryParse(), Parse(), FromHours(), ExceedsLimit().
Localizare: Domain/ValueObjects/Duration.cs
- `8. Capacity`: Capacitate validată pentru un spațiu.
Încapsulează numărul de persoane pe care le poate găzdui un spațiu.
Validare: între 1 și 100 persoane.
Proprietăți: Value, IsIndividual (capacity == 1), IsGroup (capacity > 1).
Metode: TryParse(), Parse().
Localizare: Domain/ValueObjects/Capacity.cs
- `9. TimeSlot`: Interval de timp pentru rezervare.
Încapsulează ora de început, ora de final și durata unei rezervări.
Validare: EndTime > StartTime, nu în trecut, durată maximă 8 ore.
Proprietăți: StartTime, EndTime, Duration.
Metode: TryCreate(), Create(), OverlapsWith(), IsWithinCheckInWindow(), HasStarted(), HasEnded().
Localizare: Domain/ValueObjects/TimeSlot.cs
- `10. ConfirmationCode`: Cod unic de confirmare pentru rezervări.
Încapsulează codul alfanumeric generat la confirmarea unei rezervări.
Format: RES-{yyyyMMdd}-{8 caractere GUID} (ex: RES-20260119-A1B2C3D4).
Metode: Generate(), TryParse().
Localizare: Domain/ValueObjects/ConfirmationCode.cs
- `11. UserStatistics`: Statistici agregate ale utilizatorului.
Încapsulează contoarele de activitate ale unui utilizator (rezervări, completări, anulări, no-show-uri).
Proprietăți: TotalReservations, CompletedReservations, CancelledReservations, NoShowCount, LastNoShowAt.
Proprietate calculată: ShouldBeBlocked (true dacă NoShowCount >= 3).
Metode: WithNoShow(), WithCompletedReservation(), WithCancelledReservation(), Reset().
Localizare: Domain/Entities/User/User.cs (definit ca record separat)
- `12. ReservationRule`: Regulă de rezervare pentru un tip de spațiu.
Încapsulează regulile de business pentru rezervări (durată maximă, prag aprobare).
Proprietăți: SpaceType, MaxDurationMinutes, RequiresApprovalAfterMinutes.
Utilizare: verificarea conformității rezervărilor cu regulile sistemului.
Localizare: Domain/Operations/Reservation/CheckReservationRulesOperation.cs

### Entity States
- `UnvalidatedReservation`: Când rezervarea este creată inițial din comanda utilizatorului, înainte de orice validare. Conține date brute (DateTime, Guid-uri) care nu au fost încă verificate.
- `ValidatedReservation`: Când datele rezervării au trecut validarea de bază (TimeSlot valid, user valid, spațiu disponibil, reguli respectate). Include flag-ul RequiresApproval care indică dacă necesită aprobare manuală.
- `UnvalidatedUser`: Când utilizatorul este creat inițial cu date brute (string email, string role) care nu au fost validate.
- `ValidatedUser`: Când datele utilizatorului au trecut validarea (email valid, rol valid). Include IsActive flag pentru a indica dacă contul este activ.
- `UnvalidatedSpace`: Când spațiul este creat inițial cu date brute (string type, int capacity) care nu au fost validate.
- `ValidatedSpace`: Când datele spațiului au trecut validarea (tip valid, capacitate validă). Include IsAvailable flag și lista de EquipmentIds asociate.
- `UnvalidatedEquipment`: Când echipamentul este creat inițial cu date brute (string name, string type) care nu au fost validate.
- `ValidatedEquipment`: Când datele echipamentului au trecut validarea (tip valid din enum). Include IsAvailable flag.
- `UnvalidatedPenalty`: Când penalizarea este creată inițial cu date brute (string type, string reason, int durationDays) care nu au fost validate.
- `ValidatedPenalty`: Când datele penalizării au trecut validarea (tip valid, motiv prezent, durată pozitivă). Include CreatedAt timestamp.

### Operations
1. `ValidateReservationOperation`: Validează datele brute ale rezervării (TimeSlot valid, date în viitor, durată acceptabilă). Transformă UnvalidatedReservation în ValidatedReservation sau InvalidReservation. Setează flag-ul RequiresApproval dacă durata depășește 2 ore.
2. `CheckUserEligibilityOperation`: Verifică dacă utilizatorul are dreptul să facă rezervări. Consultă starea utilizatorului și statisticile acestuia. Respinge rezervarea dacă utilizatorul este blocat (3+ no-show-uri) sau nu există în sistem. Primește ca dependență Func<User. ActiveUser?> pentru a obține utilizatorul.
3. `CheckAvailabilityOperation`: Verifică dacă spațiul solicitat este disponibil în intervalul de timp cerut. Consultă calendarul de rezervări existent pentru a detecta suprapuneri. Respinge rezervarea dacă spațiul este deja ocupat. Primește ca dependență Func<SpaceId, TimeSlot, bool> pentru verificarea disponibilității.
4. `CheckReservationRulesOperation`: Verifică conformitatea rezervării cu regulile de business (limită 2h/zi pentru spații individuale, 4h/zi pentru săli de grup). Calculează utilizarea zilnică curentă a utilizatorului și verifică dacă noua rezervare ar depăși limita. Determină dacă rezervarea necesită aprobare manuală. Primește ca dependențe funcții pentru obținerea tipului spațiului, utilizării zilnice și lista de reguli.
5. `ConfirmReservationOperation`: Confirmă rezervarea și generează codul de confirmare. Pentru rezervări care nu necesită aprobare, transformă direct în ConfirmedReservation. Pentru rezervări care necesită aprobare, transformă în PendingApprovalReservation. Când este apelată cu ApprovedBy (UserId admin), aprobă o rezervare pending și o transformă în ConfirmedReservation.
6. `CheckInOperation`: Procesează check-in-ul utilizatorului la spațiul rezervat. Verifică dacă momentul check-in-ului este în fereastra validă de ±15 minute față de ora de start. Transformă ConfirmedReservation în CheckedInReservation sau InvalidReservation dacă este în afara ferestrei. Primește ca parametru DateTime checkInTime.
7. `CheckOutOperation`: Procesează check-out-ul utilizatorului de la spațiul rezervat. Calculează durata efectivă a sesiunii (diferența între check-out și check-in). Transformă CheckedInReservation în CompletedReservation cu ActualDuration calculată. Primește ca parametru DateTime checkOutTime.
8. `CancelReservationOperation`: Procesează anularea unei rezervări de către utilizator sau administrator. Determină dacă anularea este tardivă (< 2 ore înainte de start) pentru tracking și potențiale penalizări viitoare. Transformă ValidatedReservation, PendingApprovalReservation sau ConfirmedReservation în CancelledReservation. Primește ca parametri DateTime cancellationTime și string reason.
9. `MarkNoShowOperation`: Marchează o rezervare confirmată ca no-show când utilizatorul nu s-a prezentat. Verifică dacă fereastra de check-in a expirat (15 minute după ora de start). Transformă ConfirmedReservation în NoShowReservation dacă fereastra a expirat, altfel returnează rezervarea neschimbată. Primește ca parametru DateTime currentTime.
10. `ValidatePenaltyOperation`: Validează datele brute ale penalizării (tip valid din enum, motiv prezent și non-empty, durată pozitivă). Transformă UnvalidatedPenalty în ValidatedPenalty sau InvalidPenalty. Parsează string-ul Type în enum-ul PenaltyType.
11. `ApplyPenaltyOperation`: Activează o penalizare validată și calculează perioada de blocare. Setează StartDate ca momentul curent și EndDate ca StartDate + DurationDays. Transformă ValidatedPenalty în ActivePenalty. Penalizarea activă va bloca utilizatorul asociat de la efectuarea rezervărilor.
12. `ExpirePenaltyOperation`: Verifică dacă o penalizare activă a expirat și o marchează ca atare. Compară currentTime cu EndDate pentru a determina expirarea. Transformă ActivePenalty în ExpiredPenalty dacă a expirat, altfel returnează penalizarea neschimbată. Primește ca parametru DateTime currentTime. Expirarea penalizării declanșează deblocarea utilizatorului asociat.

### Workflow
- `CreateReservationWorkflow`: Creează o nouă rezervare parcurgând toate validările necesare. Începe cu crearea unei UnvalidatedReservation din command, apoi aplică secvențial: ValidateReservationOperation (validare TimeSlot), CheckUserEligibilityOperation (verificare user activ și neblocat), CheckAvailabilityOperation (verificare spațiu disponibil), CheckReservationRulesOperation (verificare limită zilnică 2h/4h), și ConfirmReservationOperation (confirmare automată sau pending). Pipeline-ul se oprește la prima eroare și returnează ReservationFailedEvent. La succes returnează ReservationCreatedEvent sau ReservationPendingApprovalEvent.
- `ApproveReservationWorkflow`: Aprobă o rezervare care așteaptă aprobare manuală. Încarcă rezervarea existentă din repository, verifică că este în starea PendingApprovalReservation, apoi aplică ConfirmReservationOperation cu ApprovedBy setat la ID-ul administratorului. Generează ConfirmationCode și setează ApprovedAt timestamp. Returnează ReservationApprovedEvent la succes sau ReservationFailedEvent dacă rezervarea nu există sau nu este în starea corectă.
- `RejectReservationWorkflow`: Respinge o rezervare care așteaptă aprobare manuală. Încarcă rezervarea existentă din repository, verifică că este în starea PendingApprovalReservation, apoi creează direct un ReservationRejectedEvent cu motivul respingerii. Nu transformă entitatea prin operații, ci generează evenimentul direct deoarece respingerea este o decizie finală fără transformări intermediare.
- `CancelReservationWorkflow`: Anulează o rezervare existentă la cererea utilizatorului. Încarcă rezervarea din repository, verifică că utilizatorul care solicită anularea este proprietarul rezervării, verifică că rezervarea este într-o stare care permite anularea (Validated, PendingApproval, sau Confirmed - nu CheckedIn, Completed, Cancelled, NoShow), apoi aplică CancelReservationOperation care determină dacă este anulare tardivă (< 2h înainte) și setează flag-ul IsLateCancellation. Returnează ReservationCancelledEvent cu toate detaliile anulării.
- `CheckInWorkflow`: Procesează check-in-ul utilizatorului la spațiul rezervat. Încarcă rezervarea din repository, verifică că este în starea ConfirmedReservation, apoi aplică CheckInOperation care verifică dacă CheckInTime este în fereastra validă de ±15 minute față de ora de start a rezervării. Dacă este în fereastră, transformă în CheckedInReservation și returnează ReservationCheckedInEvent. Dacă este în afara ferestrei, returnează CheckInFailedEvent cu motivul eșecului.
- `CheckOutWorkflow`: Procesează check-out-ul utilizatorului de la spațiul rezervat. Încarcă rezervarea din repository, verifică că este în starea CheckedInReservation, apoi aplică CheckOutOperation care calculează ActualDuration ca diferența între CheckOutTime și CheckedInAt. Transformă în CompletedReservation cu durata efectivă calculată și returnează ReservationCheckedOutEvent. Acest eveniment declanșează actualizarea statisticilor utilizatorului (incrementare CompletedReservations).
- `DetectNoShowWorkflow`: Detectează și procesează toate rezervările no-show la momentul curent. Workflow diferit - procesează multiple rezervări și returnează o listă de evenimente. Încarcă toate rezervările confirmate fără check-in a căror fereastră de check-in a expirat (StartTime + 15min < CurrentTime). Pentru fiecare rezervare, aplică MarkNoShowOperation care transformă în NoShowReservation. Pentru fiecare no-show detectat: incrementează NoShowCount în statisticile utilizatorului, verifică dacă NoShowCount >= 3, și dacă da, blochează utilizatorul pentru 7 zile. Returnează lista de ReservationNoShowEvent și UserBlockedEvent pentru utilizatorii care au atins pragul.
- `ApplyPenaltyWorkflow`: Aplică o penalizare manuală unui utilizator. Creează o UnvalidatedPenalty din command, aplică ValidatePenaltyOperation (verifică tip valid, motiv prezent, durată pozitivă), apoi aplică ApplyPenaltyOperation care calculează StartDate = Now și EndDate = Now + DurationDays. Transformă în ActivePenalty și returnează PenaltyAppliedEvent. Acest eveniment declanșează blocarea utilizatorului în Identity & Access Context.
- `ExpirePenaltiesWorkflow`: Verifică și expiră toate penalizările care au depășit data de final. Workflow care procesează multiple penalizări și returnează o listă de evenimente. Încarcă toate penalizările active a căror EndDate <= CurrentTime. Pentru fiecare penalizare, aplică ExpirePenaltyOperation care transformă ActivePenalty în ExpiredPenalty și setează ExpiredAt = CurrentTime. Pentru fiecare penalizare expirată, apelează UnblockUser pentru a debloca utilizatorul asociat. Returnează lista de PenaltyExpiredEvent și UserUnblockedEvent.

## Rulare

```bash
#Compilează
dotnet build

#Rulează aplicația
cd src/StudySpaceReservation.ConsoleApp
dotnet run
```

## Lecții Învățate

### Ce a funcționat bine cu AI
- Structurarea proiectului
- Rezolvarea de erori
- Generarea de cod uneori
- Explicarea unor functionalitati

### Limitări ale AI identificate
- Cand genereaza cod nu este complet sau plin de erori

### Prompturi Utile
```
Sunt în procesul de Event Storming pentru un sistem de Study Space Reservation.
Descriere: Un sistem pentru rezervarea sălilor de studiu, a sălilor de grup și a echipamentelor din bibliotecă/cămin.

Actorii principali sunt:
- Studenți (rezervă spații, echipamente)
- Bibliotecar/Administrator (aprobă, monitorizează utilizarea)
- Sistem automat (gestionează disponibilitatea, trimite reminder-e)

Scenariile cheie includ:
- Studentul caută spații disponibile (filtru: capacitate, echipament, interval orar)
- Sistemul verifică regulile (max 2h/zi pentru spații individuale, max 4h pentru săli de grup)
- Rezervarea este confirmată automat sau necesită aprobare pentru intervale lungi
- Penalizări pentru anulări repetate (3 no-show-uri = blocare 1 săptămână)

Ajută-mă să identific evenimentele de domeniu (domain events) care ar putea apărea în acest sistem. 
Pentru fiecare eveniment, specifică:
1. Numele evenimentului (la trecut, ex: "ExamenPlanificat", "CazareAprobată")
2. Cine/ce declanșează evenimentul
3. Ce date sunt asociate evenimentului
4. Ce alte evenimente ar putea urma

Formatul: EventName | Trigger | Data | Subsequent Events
```
```
Creaza o aplicatie in consola in c# si o baza de date care trebuie sa contina:
Entități principale:
users(Reprezintă studenți, bibliotecari și administratori.), spaces(Săli de studiu individuale, săli de grup etc.), equipment(Echipamente rezervabile (proiector, laptop etc.)), space_equipment(Echipamente disponibile într-un spațiu).
Rezervări și disponibilitate:
reservations(Central – rezervări de spații sau echipamente), reservation_equipment(Echipamente asociate unei rezervări).
Reguli și penalizări:
reservation_rules(Exemple: individual → 2h, group → 4h), penalties(Istoric penalizări utilizatori), user_statistics(Pentru evaluarea rapidă a penalizărilor, Logică: dacă no_show_count >= 3 → blocare 7 zile).
Reminder-e automate:
notifications(Gestionate de sistemul automat).
Relații (ER – pe scurt):
users 1───∞ reservations
spaces 1───∞ reservations
spaces ∞───∞ equipment
reservations ∞───∞ equipment
users 1───1 user_statistics
users 1───∞ penalties
Iar pentru codul aplicatiei trebuie sa se urmareasca urmatoarele pattern-uri:
Value Objects
Use record types with immutability and validation:

Private constructor with validation
Static TryParse method for safe parsing
Validation logic in private static IsValid method
Override ToString() for serialization
Throw domain-specific exceptions
Entity States
Model entity lifecycle as separate immutable states:

Interface IEntityName as base type
Each state = separate record with internal constructor
Use IReadOnlyCollection<T> for collections
Group all states in static class EntityName
Include InvalidEntity state with IEnumerable<string> Reasons
Domain Operations
Transform entities through their lifecycle:

Inherit from DomainOperation<TEntity, TState, TResult> or EntityOperation
Use pattern matching in Transform method to handle all states
Override only relevant OnXxx methods (OnUnvalidated, OnValidated, etc.)
Default implementation returns same entity (identity function)
Inject dependencies via constructor as Func<Input, Output>
Workflows
Compose operations into business process pipelines:

Public Execute method that takes a command and dependencies
Create initial unvalidated entity from command
Chain operations: result = operation.Transform(result)
No business logic in workflow (only composition)
Convert final state to event using pattern matching
Return event (success or failure)
Events
Represent outcomes using discriminated unions:

Interface IEntityActionEvent as base type
Success event: EntityActionSucceededEvent with relevant data
Failure event: EntityActionFailedEvent with IEnumerable<string> Reasons
Extension method ToEvent() for conversion using pattern matching
```

```
Cum arata structura proiectului
```
