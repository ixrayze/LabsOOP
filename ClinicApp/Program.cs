using ClinicApp;
using ClinicApp.Enums;
using ClinicApp.Managers;
using ClinicApp.Models;
using ClinicApp.Utils;
using System.Globalization;
using System.Text;
using ClinicApp.Interfaces;
using ClinicApp.Comparators;
using ClinicApp.Events;
using ClinicApp.Extensions;


public class Program
{
    public static void Main()
    {
        Thread.CurrentThread.CurrentCulture =
            CultureInfo.InvariantCulture;

        Console.OutputEncoding = Encoding.UTF8;

        Clinic clinic = new Clinic("Медична Клініка");

        // Підписка до початкових даних — тож і їхні записи викличуть обробник.
        clinic.Appointments.AppointmentBooked += OnAppointmentBookedConsole;

        clinic.Patients.Add(new Patient(
            "Іван",
            "Петренко",
            new DateTime(1985, 5, 15),
            BloodType.APositive,
            "0501234567"));

        clinic.Patients.Add(new Patient(
            "Олена",
            "Коваль",
            new DateTime(1993, 8, 20),
            BloodType.BNegative,
            "0672345678"));

        clinic.Patients.Add(new Patient(
            "Максим",
            "Бойко",
            new DateTime(2010, 3, 10),
            BloodType.OPositive,
            "0933456789"));

        clinic.Patients.Add(new Patient(
            "Марія",
            "Ткач"));

        Doctor doctor1 = new Doctor(
            "Олег",
            "Сидоренко",
            Speciality.Cardiology,
            "LIC-001",
            "0441234567");

        Doctor doctor2 = new Doctor(
            "Наталія",
            "Мороз",
            Speciality.Neurology,
            "LIC-002",
            "0442345678");

        Doctor doctor3 = new Doctor(
            "Андрій",
            "Власенко",
            Speciality.Pediatrics,
            "LIC-003",
            "0443456789");

        doctor1.Schedule = new WorkSchedule(8, 16);
        doctor2.Schedule = new WorkSchedule(9, 18);
        doctor3.Schedule = new WorkSchedule(8, 17);

        WorkSchedule morning = new WorkSchedule(8, 16);
        WorkSchedule evening = new WorkSchedule(14, 22);

        Console.WriteLine(morning);
        Console.WriteLine(evening);
        Console.WriteLine(morning.IsNow);

        WorkSchedule copy = morning;
        copy = new WorkSchedule(9, 17);

        Console.WriteLine(morning);
        Console.WriteLine(copy);

        clinic.Doctors.Add(doctor1);
        clinic.Doctors.Add(doctor2);
        clinic.Doctors.Add(doctor3);
        
        SeedMedicalRecords(clinic);


        clinic.Appointments.Book(
            1,
            1,
            new DateTime(2026, 5, 9, 10, 0, 0),
            30);

        clinic.Appointments.BookUrgent(
            2,
            2,
            new DateTime(2026, 5, 9, 11, 0, 0),
            "біль у грудях",
            45);

        clinic.Appointments.BookSpecialist(
            3,
            3,
            new DateTime(2026, 5, 10, 9, 0, 0),
            "кардіологія",
            20);

        Console.WriteLine();
        Console.WriteLine("== new vs override ==");

        UrgentAppointment urgent =
            new UrgentAppointment(
                1,
                1,
                DateTime.Today.AddDays(1),
                "тест");

        Appointment appointment = urgent;

        Console.WriteLine(
            $"Через Appointment: {appointment.GetDescription()} | " +
            $"пріоритет {appointment.GetPriority()}");

        Console.WriteLine(
            $"Через UrgentAppointment: {urgent.GetDescription()} | " +
            $"пріоритет {urgent.GetPriority()}");

        string name =
            clinic.Patients.FindById(99)?.FullName
            ?? "не знайдено";

        TestGrowablePatientManager();

        // Сесію завантажуємо після початкових даних: дублікати Load пропустить сам.
        if (clinic.Session.Exists())
        {
            Console.WriteLine();
            Console.Write("Знайдено збережену сесію. Завантажити? (y/n): ");

            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                int loaded = clinic.Session.Load(clinic);

                Console.WriteLine($"Завантажено {loaded} пацієнтів.");
                clinic.Logger.LogInfo($"Сесію завантажено: {loaded} пацієнтів");
            }
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Головне меню ===");
            Console.WriteLine("1. Пацієнти      — реєстрація, пошук");
            Console.WriteLine("2. Лікарі        — персонал, розклад");
            Console.WriteLine("3. Записи        — прийоми, скасування");
            Console.WriteLine("4. Медична картка — діагнози, рецепти");
            Console.WriteLine("5. Рахунки       — оплата, борги");
            Console.WriteLine("6. Черга         — очікування, прийом");
            Console.WriteLine("7. Звіт          — загальна статистика");
            Console.WriteLine("8. Аналітика     — рейтинги лікарів і пацієнтів");
            Console.WriteLine("9. Плани лікування — рефлексія, атрибути");
            Console.WriteLine("10. Файли        — журнал, звіти, імпорт");
            Console.WriteLine("11. Звіти        — спеціальності, топи, виручка по місяцях");
            Console.WriteLine("12. Фільтри      — Func, Action, Pipeline");
            Console.WriteLine("0. Вийти");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine()!;

            try
            {
                if (choice == "0" || choice == null)
                {
                    if (choice == "0")
                    {
                        // Підсумок — явна дія користувача перед виходом, а не реакція на подію.
                        clinic.Tracker.PrintSummary();

                        try
                        {
                            clinic.Tracker.SaveSummary();
                            Console.WriteLine("Підсумок збережено у session_summary.txt.");
                        }
                        catch (IOException ex)
                        {
                            Console.WriteLine($"Не вдалося зберегти підсумок: {ex.Message}");
                        }
                        catch (UnauthorizedAccessException ex)
                        {
                            Console.WriteLine($"Немає доступу до файлу підсумку: {ex.Message}");
                        }

                        SaveSessionOnExit(clinic);
                    }

                    break;
                }

                if (choice == "1")
                {
                    PatientsMenu(clinic);
                }
                else if (choice == "2")
                {
                    DoctorsMenu(clinic);
                }
                else if (choice == "3")
                {
                    AppointmentsMenu(clinic);
                }
                else if (choice == "4")
                {
                    MedicalRecordsMenu(clinic);
                }
                else if (choice == "5")
                {
                    BillingMenu(clinic);
                }
                else if (choice == "6")
                {
                    WaitingRoomMenu(clinic);
                }
                else if (choice == "7")
                {
                    clinic.GenerateReport();
                }
                else if (choice == "8")
                {
                    AnalyticsMenu(clinic);
                }
                else if (choice == "9")
                {
                    TreatmentPlansMenu(clinic);
                }
                else if (choice == "10")
                {
                    FilesMenu(clinic);
                }
                else if (choice == "11")
                {
                    ReportsMenu(clinic);
                }
                else if (choice == "12")
                {
                    FunctionalMenu(clinic);
                }
                else
                {
                    Console.WriteLine("Невідомий пункт меню.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine(
                    "Введіть число у правильному форматі.");
                clinic.Logger.LogWarning(
                    "Помилка введення: некоректний формат числа.");
            }
            catch (OverflowException)
            {
                Console.WriteLine(
                    "Введене число завелике.");
                clinic.Logger.LogWarning(
                    "Помилка введення: число завелике.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(
                    $"Помилка: {ex.Message}");
                clinic.Logger.LogWarning(
                    $"Помилка введення: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(
                    $"Помилка: {ex.Message}");
                clinic.Logger.LogWarning(
                    $"Помилка введення: {ex.Message}");
            }
        }
    }
    
    public static void AnalyticsMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Аналітика ───────────────────");
            Console.WriteLine("  1. Лікарі за навантаженням");
            Console.WriteLine("  2. Лікарі за виручкою");
            Console.WriteLine("  3. Лікарі за іменем");
            Console.WriteLine("  4. Пацієнти за кількістю візитів");
            Console.WriteLine("  5. Пацієнти за витратами");
            Console.WriteLine("  0. Назад");
            Console.Write("Оберіть: ");

            string? choice = Console.ReadLine();

            if (choice == "0" || choice == null)
            {
                return;
            }

            if (choice == "1")
            {
                List<DoctorStats> stats = CollectDoctorStats(clinic);

                // Sort() без аргументу використовує IComparable<DoctorStats>.
                stats.Sort();

                DisplayDoctorStats(stats);
            }
            else if (choice == "2")
            {
                List<DoctorStats> stats = CollectDoctorStats(clinic);

                stats.Sort(new DoctorStatsByRevenue());

                DisplayDoctorStats(stats);
            }
            else if (choice == "3")
            {
                List<DoctorStats> stats = CollectDoctorStats(clinic);

                stats.Sort(new DoctorStatsByName());

                DisplayDoctorStats(stats);
            }
            else if (choice == "4")
            {
                List<PatientStats> stats = CollectPatientStats(clinic);

                // Sort() без аргументу використовує IComparable<PatientStats>.
                stats.Sort();

                DisplayPatientStats(stats);
            }
            else if (choice == "5")
            {
                List<PatientStats> stats = CollectPatientStats(clinic);

                stats.Sort(new PatientStatsBySpent());

                DisplayPatientStats(stats);
            }
            else
            {
                Console.WriteLine("Невідомий пункт меню.");
            }
        }
    }

    // Ітератор не можна сортувати напряму, тому збираємо його результат у List.
    public static List<DoctorStats> CollectDoctorStats(Clinic clinic)
    {
        List<DoctorStats> result = new List<DoctorStats>();

        foreach (DoctorStats stats in clinic.Analytics.ComputeDoctorStats())
        {
            result.Add(stats);
        }

        return result;
    }

    public static List<PatientStats> CollectPatientStats(Clinic clinic)
    {
        List<PatientStats> result = new List<PatientStats>();

        foreach (PatientStats stats in clinic.Analytics.ComputePatientStats())
        {
            result.Add(stats);
        }

        return result;
    }

    public static void DisplayDoctorStats(List<DoctorStats> stats)
    {
        if (stats.Count == 0)
        {
            Console.WriteLine("Лікарів не знайдено.");
            return;
        }

        foreach (DoctorStats item in stats)
        {
            Console.WriteLine(item);
        }
    }

    public static void DisplayPatientStats(List<PatientStats> stats)
    {
        if (stats.Count == 0)
        {
            Console.WriteLine("Пацієнтів не знайдено.");
            return;
        }

        foreach (PatientStats item in stats)
        {
            Console.WriteLine(item);
        }
    }

    public static void OnAppointmentBookedConsole(object? sender, AppointmentEventArgs e) =>
        Console.WriteLine(
            $"  [EVENT] Запис #{e.AppointmentId} створено: " +
            $"пацієнт #{e.PatientId} → лікар #{e.DoctorId}, {e.ScheduledAt:dd.MM.yyyy HH:mm}");

    public static void SaveSessionOnExit(Clinic clinic)
    {
        Console.Write("Зберегти сесію? (y/n): ");

        if (Console.ReadLine()?.Trim().ToLower() != "y")
        {
            return;
        }

        // Помилка запису не повинна обірвати вихід мовчки — користувач має дізнатися, що дані не збережено.
        try
        {
            clinic.Session.Save(clinic);

            Console.WriteLine("Сесію збережено.");
            clinic.Logger.LogInfo("Сесію збережено");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Не вдалося зберегти сесію: {ex.Message}");
            clinic.Logger.LogError($"Помилка збереження сесії: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Немає доступу до файлу сесії: {ex.Message}");
            clinic.Logger.LogError($"Помилка збереження сесії: {ex.Message}");
        }
    }

    public static void FunctionalMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Фільтри ─────────────────────");
            Console.WriteLine("  1. Неоплачені прийоми і сума");
            Console.WriteLine("  2. Майбутні записи дорожчі за N грн");
            Console.WriteLine("  3. Повнолітні пацієнти");
            Console.WriteLine("  4. Лікарі з хоч одним записом");
            Console.WriteLine("  5. Термінові і майбутні");
            Console.WriteLine("  6. Термінові або прострочені");
            Console.WriteLine("  7. Дві дії над кожним записом");
            Console.WriteLine("  8. Повний пайплайн: фільтр → дія");
            Console.WriteLine("  0. Назад");
            Console.Write("Оберіть: ");

            string? choice = Console.ReadLine();

            if (choice == "0" || choice == null)
            {
                return;
            }

            Appointment[] all = clinic.Appointments.GetAll();

            if (choice == "1")
            {
                Appointment[] unpaid = all.Unpaid().ToArray();

                clinic.Appointments.DisplayList(unpaid);
                Console.WriteLine($"Загальна сума: {unpaid.TotalCost():F2} грн");
            }
            else if (choice == "2")
            {
                Console.Write("Поріг, грн: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal threshold))
                {
                    Console.WriteLine("Введіть число.");
                    continue;
                }

                clinic.Appointments.DisplayList(all.Upcoming().CostAbove(threshold).ToArray());
            }
            else if (choice == "3")
            {
                Patient[] adults = clinic.Patients.GetAll().Adults().ToArray();

                if (adults.Length == 0)
                {
                    Console.WriteLine("Повнолітніх пацієнтів немає.");
                }

                foreach (Patient patient in adults)
                {
                    Console.WriteLine(patient);
                }
            }
            else if (choice == "4")
            {
                Doctor[] busy = clinic.Doctors.GetAll().WithAppointments(all).ToArray();

                if (busy.Length == 0)
                {
                    Console.WriteLine("Лікарів із записами немає.");
                }

                foreach (Doctor doctor in busy)
                {
                    Console.WriteLine(doctor);
                }
            }
            else if (choice == "5")
            {
                AppointmentFilter filter = new AppointmentFilter()
                    .Add(a => a is UrgentAppointment)
                    .And(a => a.IsUpcoming);

                clinic.Appointments.DisplayList(filter.Apply(all).ToArray());
            }
            else if (choice == "6")
            {
                // Лямбда захоплює масив overdue — умова «прострочений» береться з методу розширення Overdue().
                Appointment[] overdue = all.Overdue().ToArray();

                AppointmentFilter filter = new AppointmentFilter()
                    .Add(a => a is UrgentAppointment)
                    .Or(a => overdue.Contains(a));

                clinic.Appointments.DisplayList(filter.Apply(all).ToArray());
            }
            else if (choice == "7")
            {
                // Методи як значення: вивід і запис у лог зберігаються у змінних типу Action.
                Action<Appointment> print = clinic.Appointments.DisplayAppointment;
                Action<Appointment> log = a => clinic.Logger.LogInfo($"Переглянуто запис #{a.Id}");

                new AppointmentProcessor()
                    .Combine(print, log)
                    .Execute(all);

                Console.WriteLine($"Записано в лог: {all.Length}");
            }
            else if (choice == "8")
            {
                // Pipeline зберігає умови між викликами — без Reset вони б накопичувались.
                clinic.Pipeline.Reset();

                int count = clinic.Pipeline
                    .Filter(a => !a.IsPaid)
                    .Filter(a => a.IsUpcoming)
                    .Then(clinic.Appointments.DisplayAppointment)
                    .Execute(all);

                Console.WriteLine($"Оброблено: {count} записів.");
            }
            else
            {
                Console.WriteLine("Невідомий пункт меню.");
            }
        }
    }

    public static void ReportsMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Звіти ───────────────────────");
            Console.WriteLine("  1. Спеціальності");
            Console.WriteLine("  2. Найзавантаженіший лікар");
            Console.WriteLine("  3. Пацієнти з кількома візитами");
            Console.WriteLine("  4. Топ-3 лікарів за виручкою");
            Console.WriteLine("  5. Чи є термінові записи");
            Console.WriteLine("  6. Активні спеціальності");
            Console.WriteLine("  7. Виручка по місяцях");
            Console.WriteLine("  0. Назад");
            Console.Write("Оберіть: ");

            string? choice = Console.ReadLine();

            if (choice == "0" || choice == null)
            {
                return;
            }

            if (choice == "1")
            {
                SpecialityReport[] reports = clinic.Reports.GetSpecialityStats().ToArray();

                if (reports.Length == 0)
                {
                    Console.WriteLine("Немає лікарів.");
                }

                foreach (SpecialityReport report in reports)
                {
                    Console.WriteLine(report);
                }
            }
            else if (choice == "2")
            {
                string? name = clinic.Reports.FindBusiestDoctorName();

                Console.WriteLine(name ?? "Немає лікарів.");
            }
            else if (choice == "3")
            {
                Console.Write("Мінімальна кількість візитів: ");

                if (!int.TryParse(Console.ReadLine(), out int minVisits) || minVisits <= 0)
                {
                    Console.WriteLine("Введіть додатне ціле число.");
                    continue;
                }

                string[] names = clinic.Reports.GetPatientsWithMultipleVisits(minVisits).ToArray();

                if (names.Length == 0)
                {
                    Console.WriteLine("Таких пацієнтів немає.");
                }

                foreach (string name in names)
                {
                    Console.WriteLine(name);
                }
            }
            else if (choice == "4")
            {
                DoctorStats[] top = clinic.Reports.GetTopEarners(3).ToArray();

                if (top.Length == 0)
                {
                    Console.WriteLine("Немає лікарів.");
                }

                for (int i = 0; i < top.Length; i++)
                {
                    Console.WriteLine($"  {i + 1}. {top[i].FullName} — {top[i].TotalRevenue:F2} грн");
                }
            }
            else if (choice == "5")
            {
                Console.WriteLine(clinic.Reports.HasAnyUrgentAppointments() ? "Так" : "Ні");
            }
            else if (choice == "6")
            {
                Speciality[] specialities = clinic.Reports.GetActiveSpecialities().ToArray();

                if (specialities.Length == 0)
                {
                    Console.WriteLine("Немає лікарів.");
                }

                foreach (Speciality speciality in specialities)
                {
                    Console.WriteLine(ClinicFormatter.FormatSpeciality(speciality));
                }
            }
            else if (choice == "7")
            {
                (int Year, int Month, decimal Total)[] months =
                    clinic.Reports.GetMonthlyRevenue().ToArray();

                if (months.Length == 0)
                {
                    Console.WriteLine("Записів немає.");
                }

                foreach ((int Year, int Month, decimal Total) month in months)
                {
                    Console.WriteLine(
                        $"{month.Year}/{month.Month.ToString("D2")} — {month.Total:F2} грн");
                }
            }
            else
            {
                Console.WriteLine("Невідомий пункт меню.");
            }
        }
    }

    public static void FilesMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Файли ──────────────────────────────");
            Console.WriteLine("  1. Останні рядки лога");
            Console.WriteLine("  2. Очистити лог");
            Console.WriteLine("  3. Експортувати всі звіти");
            Console.WriteLine("  4. Імпорт пацієнтів з CSV");
            Console.WriteLine("  0. Назад");
            Console.Write("Оберіть: ");

            string? choice = Console.ReadLine();

            if (choice == "0" || choice == null)
            {
                return;
            }

            if (choice == "1")
            {
                Console.Write("Скільки рядків показати: ");

                if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
                {
                    Console.WriteLine("Введіть додатне ціле число.");
                    continue;
                }

                string[] lines = clinic.Logger.GetLastLines(count);

                if (lines.Length == 0)
                {
                    Console.WriteLine("Лог порожній.");
                    continue;
                }

                for (int i = 0; i < lines.Length; i++)
                {
                    Console.WriteLine(lines[i]);
                }
            }
            else if (choice == "2")
            {
                clinic.Logger.Clear();
                Console.WriteLine("Лог очищено.");
            }
            else if (choice == "3")
            {
                try
                {
                    string[] paths = clinic.Exporter.ExportAll();

                    Console.WriteLine("Звіти збережено:");

                    for (int i = 0; i < paths.Length; i++)
                    {
                        Console.WriteLine($"  {paths[i]}");
                    }

                    clinic.Logger.LogInfo($"Експортовано звітів: {paths.Length}");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Не вдалося записати звіт: {ex.Message}");
                    clinic.Logger.LogError($"Помилка експорту: {ex.Message}");
                }
                catch (UnauthorizedAccessException ex)
                {
                    Console.WriteLine($"Немає доступу до файлу: {ex.Message}");
                    clinic.Logger.LogError($"Помилка експорту: {ex.Message}");
                }
            }
            else if (choice == "4")
            {
                Console.Write("Шлях до CSV-файлу: ");

                string path = Console.ReadLine() ?? "";

                ImportResult result =
                    new CsvImporter().ImportPatients(clinic, path.Trim());

                result.Print();

                clinic.Logger.LogInfo(
                    $"Імпорт пацієнтів з {path.Trim()}: " +
                    $"імпортовано {result.Imported}, пропущено {result.Skipped}");
            }
            else
            {
                Console.WriteLine("Невідомий пункт меню.");
            }
        }
    }

    public static void TreatmentPlansMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Плани лікування ────────────────────");
            Console.WriteLine("  1. Показати всі плани");
            Console.WriteLine("  2. Додати план лікування");
            Console.WriteLine("  3. Плани пацієнта");
            Console.WriteLine("  4. Активувати план");
            Console.WriteLine("  5. Завершити план");
            Console.WriteLine("  6. Скасувати план");
            Console.WriteLine("  7. Інформація про тип TreatmentPlan");
            Console.WriteLine("  0. Назад");
            Console.Write("Оберіть: ");

            string? choice = Console.ReadLine();

            if (choice == "0" || choice == null)
            {
                return;
            }

            if (choice == "1")
            {
                DisplayTreatmentPlans(clinic.TreatmentPlans.GetAll());
            }
            else if (choice == "2")
            {
                // Форма будується через рефлексію за атрибутами TreatmentPlan;
                // невалідний план Add не прийме і сам виведе помилки.
                TreatmentPlan plan = FormBuilder.Build<TreatmentPlan>();

                clinic.TreatmentPlans.Add(plan);
            }
            else if (choice == "3")
            {
                Console.Write("ID пацієнта: ");

                if (!int.TryParse(Console.ReadLine(), out int patientId))
                {
                    Console.WriteLine("Некоректний ID пацієнта.");
                    continue;
                }

                DisplayTreatmentPlans(clinic.TreatmentPlans.GetByPatient(patientId));
            }
            else if (choice == "4")
            {
                TreatmentPlan? plan = AskTreatmentPlan(clinic);

                if (plan == null)
                {
                    continue;
                }

                if (plan.Activate())
                {
                    Console.WriteLine($"План [{plan.Id}] активовано.");
                }
                else
                {
                    Console.WriteLine(
                        $"Неможливо активувати план зі статусом {plan.Status}.");
                }
            }
            else if (choice == "5")
            {
                TreatmentPlan? plan = AskTreatmentPlan(clinic);

                if (plan == null)
                {
                    continue;
                }

                // Через менеджер, а не plan.Complete(): лише так піднімається PlanCompleted.
                if (clinic.TreatmentPlans.Complete(plan.Id))
                {
                    Console.WriteLine($"План [{plan.Id}] завершено.");
                }
                else
                {
                    Console.WriteLine(
                        $"Неможливо завершити план зі статусом {plan.Status}.");
                }
            }
            else if (choice == "6")
            {
                TreatmentPlan? plan = AskTreatmentPlan(clinic);

                if (plan == null)
                {
                    continue;
                }

                if (plan.Cancel())
                {
                    Console.WriteLine($"План [{plan.Id}] скасовано.");
                }
                else
                {
                    Console.WriteLine(
                        $"Неможливо скасувати план зі статусом {plan.Status}.");
                }
            }
            else if (choice == "7")
            {
                // Рефлексія працює з типом, екземпляр не потрібен.
                ModelValidator.PrintInfo(typeof(TreatmentPlan));
            }
            else
            {
                Console.WriteLine("Невідомий пункт меню.");
            }
        }
    }

    public static TreatmentPlan? AskTreatmentPlan(Clinic clinic)
    {
        Console.Write("ID плану: ");

        if (!int.TryParse(Console.ReadLine(), out int planId))
        {
            Console.WriteLine("Некоректний ID плану.");
            return null;
        }

        TreatmentPlan? plan = clinic.TreatmentPlans.GetById(planId);

        if (plan == null)
        {
            Console.WriteLine("План не знайдено.");
        }

        return plan;
    }

    public static void DisplayTreatmentPlans(TreatmentPlan[] plans)
    {
        if (plans.Length == 0)
        {
            Console.WriteLine("Планів лікування не знайдено.");
            return;
        }

        for (int i = 0; i < plans.Length; i++)
        {
            Console.WriteLine(plans[i]);
        }
    }

    public static void WaitingRoomMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Черга ===");
            Console.WriteLine("1. Додати пацієнта до черги");
            Console.WriteLine("2. Прийняти першого");
            Console.WriteLine("3. Хто перший?");
            Console.WriteLine("4. Переглянути всю чергу");
            Console.WriteLine("0. Назад");
            Console.Write("Оберіть: ");

            string? choice = Console.ReadLine();

            if (choice == "0" || choice == null)
            {
                return;
            }

            if (choice == "1")
            {
                Console.Write("ID пацієнта: ");

                if (!int.TryParse(Console.ReadLine(), out int patientId))
                {
                    Console.WriteLine("Некоректний ID пацієнта.");
                    continue;
                }

                Patient? patient = clinic.Patients.FindById(patientId);

                if (patient == null)
                {
                    Console.WriteLine("Пацієнта не знайдено.");
                    continue;
                }

                clinic.WaitingRoom.Enqueue(patient);

                Console.WriteLine(
                    $"Пацієнта {patient.FullName} додано до черги.");
            }
            else if (choice == "2")
            {
                try
                {
                    Patient patient = clinic.WaitingRoom.Dequeue();

                    Console.WriteLine(
                        $"Прийнято: {patient.FullName}. " +
                        $"У черзі лишилось: {clinic.WaitingRoom.Count}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            else if (choice == "3")
            {
                try
                {
                    Patient patient = clinic.WaitingRoom.Peek();

                    Console.WriteLine($"Перший у черзі: {patient.FullName}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            else if (choice == "4")
            {
                Patient[] patients = clinic.WaitingRoom.ToArray();

                if (patients.Length == 0)
                {
                    Console.WriteLine("Черга порожня.");
                    continue;
                }

                Console.WriteLine("=== Поточна черга ===");

                for (int i = 0; i < patients.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {patients[i].FullName}");
                }
            }
            else
            {
                Console.WriteLine("Невідомий пункт меню.");
            }
        }
    }

    
    public static void BillingMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("— Рахунки ————————————");
            Console.WriteLine("1. Борги пацієнта");
            Console.WriteLine("2. Всі неоплачені записи");
            Console.WriteLine("3. Оплатити запис");
            Console.WriteLine("4. Загальний борг клініки");
            Console.WriteLine("0. Назад");
            Console.Write("Оберіть: ");

            string? choice = Console.ReadLine();

            if (choice == "0" || choice == null)
            {
                return;
            }
            else if (choice == "1")
            {
                Console.Write("ID пацієнта: ");

                if (!int.TryParse(Console.ReadLine(), out int patientId))
                {
                    continue;
                }

                IPayable[] unpaid =
                    clinic.Billing.GetUnpaidByPatient(patientId);

                Console.WriteLine(
                    $"Неоплачені записи пацієнта #{patientId}:");

                clinic.Billing.DisplayUnpaid(unpaid);

                Console.WriteLine(
                    $"Борг: {clinic.Billing.GetPatientDebt(patientId):F2} грн");
            }
            else if (choice == "2")
            {
                IPayable[] unpaid = clinic.Billing.GetAllUnpaid();

                clinic.Billing.DisplayUnpaid(unpaid);
            }
            else if (choice == "3")
            {
                Console.Write("ID запису для оплати: ");

                if (!int.TryParse(Console.ReadLine(), out int appointmentId))
                {
                    continue;
                }

                if (clinic.Billing.PayAppointment(appointmentId))
                {
                    Console.WriteLine($"Запис [{appointmentId}] оплачено.");
                }
                else
                {
                    Console.WriteLine(
                        "Не вдалося оплатити: запис не знайдено, вже оплачено або скасовано.");
                }
            }
            else if (choice == "4")
            {
                Console.WriteLine(
                    $"Загальний борг по клініці: {clinic.Billing.GetTotalDebt():F2} грн");
            }
        }
    }
    
    public static void MedicalRecordsMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("=== Медична картка ===");
        Console.WriteLine("1. Записи пацієнта");
        Console.WriteLine("2. Зведення пацієнта");
        Console.WriteLine("3. Додати діагноз");
        Console.WriteLine("4. Додати аналіз");
        Console.WriteLine("5. Додати рецепт");
        Console.WriteLine("6. Записи лікаря");
        Console.WriteLine("0. Назад");
        Console.Write("Ваш вибір: ");

        string choice = Console.ReadLine()!;

        if (choice == "0" || choice == null)
        {
            break;
        }

        try
        {
            if (choice == "1")
            {
                Console.Write("ID пацієнта: ");
                int patientId = int.Parse(Console.ReadLine()!);

                Patient? patient =
                    clinic.Patients.FindById(patientId);

                if (patient == null)
                {
                    Console.WriteLine("Пацієнта не знайдено.");
                    continue;
                }

                MedicalRecord[] records =
                    clinic.MedicalRecords.GetByPatient(patientId);

                clinic.MedicalRecords.DisplayList(records);
            }
            else if (choice == "2")
            {
                Console.Write("ID пацієнта: ");
                int patientId = int.Parse(Console.ReadLine()!);

                Patient? patient =
                    clinic.Patients.FindById(patientId);

                if (patient == null)
                {
                    Console.WriteLine("Пацієнта не знайдено.");
                    continue;
                }

                clinic.MedicalRecords
                    .DisplayPatientSummary(patientId);
            }
            else if (choice == "3")
            {
                Console.Write("ID пацієнта: ");
                int patientId = int.Parse(Console.ReadLine()!);

                Console.Write("ID лікаря: ");
                int doctorId = int.Parse(Console.ReadLine()!);

                if (clinic.Patients.FindById(patientId) == null)
                {
                    Console.WriteLine("Пацієнта не знайдено.");
                    continue;
                }

                if (clinic.Doctors.FindById(doctorId) == null)
                {
                    Console.WriteLine("Лікаря не знайдено.");
                    continue;
                }

                Console.Write("Код діагнозу: ");
                string diagnosisCode =
                    Console.ReadLine()!;

                Console.Write("Опис: ");
                string description =
                    Console.ReadLine()!;

                Console.Write("Хронічне? (1=так, 0=ні): ");
                bool isChronic =
                    Console.ReadLine() == "1";

                Diagnosis diagnosis =
                    new Diagnosis(
                        patientId,
                        doctorId,
                        DateTime.Today,
                        diagnosisCode,
                        description,
                        isChronic);

                clinic.MedicalRecords.Add(diagnosis);
            }
            else if (choice == "4")
            {
                Console.Write("ID пацієнта: ");
                int patientId = int.Parse(Console.ReadLine()!);

                Console.Write("ID лікаря: ");
                int doctorId = int.Parse(Console.ReadLine()!);

                if (clinic.Patients.FindById(patientId) == null)
                {
                    Console.WriteLine("Пацієнта не знайдено.");
                    continue;
                }

                if (clinic.Doctors.FindById(doctorId) == null)
                {
                    Console.WriteLine("Лікаря не знайдено.");
                    continue;
                }

                Console.Write("Назва аналізу: ");
                string testName =
                    Console.ReadLine()!;

                Console.Write("Значення: ");
                string valueInput =
                    Console.ReadLine()!;

                if (!double.TryParse(
                        valueInput,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double value))
                {
                    Console.WriteLine(
                        "Некоректне числове значення.");
                    continue;
                }

                Console.Write("Одиниці виміру: ");
                string unit =
                    Console.ReadLine()!;

                Console.Write(
                    "Норма (наприклад 4.0-9.0): ");
                string referenceRange =
                    Console.ReadLine()!;

                Console.Write("В нормі? (1=так, 0=ні): ");
                bool isNormal =
                    Console.ReadLine() == "1";

                LabResult result =
                    new LabResult(
                        patientId,
                        doctorId,
                        DateTime.Today,
                        testName,
                        value,
                        unit,
                        referenceRange,
                        isNormal);

                clinic.MedicalRecords.Add(result);
            }
            else if (choice == "5")
            {
                Console.Write("ID пацієнта: ");
                int patientId = int.Parse(Console.ReadLine()!);

                Console.Write("ID лікаря: ");
                int doctorId = int.Parse(Console.ReadLine()!);

                if (clinic.Patients.FindById(patientId) == null)
                {
                    Console.WriteLine("Пацієнта не знайдено.");
                    continue;
                }

                if (clinic.Doctors.FindById(doctorId) == null)
                {
                    Console.WriteLine("Лікаря не знайдено.");
                    continue;
                }

                Console.Write("Препарат: ");
                string medicationName =
                    Console.ReadLine()!;

                Console.Write("Дозування: ");
                string dosage =
                    Console.ReadLine()!;

                Console.Write("Кількість днів: ");
                int durationDays =
                    int.Parse(Console.ReadLine()!);

                Console.Write(
                    "Інструкція (Enter — пропустити): ");
                string instructions =
                    Console.ReadLine() ?? "";

                Prescription prescription =
                    new Prescription(
                        patientId,
                        doctorId,
                        DateTime.Today,
                        medicationName,
                        dosage,
                        durationDays,
                        instructions);

                clinic.MedicalRecords.Add(prescription);
            }
            else if (choice == "6")
            {
                Console.Write("ID лікаря: ");
                int doctorId =
                    int.Parse(Console.ReadLine()!);

                Doctor? doctor =
                    clinic.Doctors.FindById(doctorId);

                if (doctor == null)
                {
                    Console.WriteLine("Лікаря не знайдено.");
                    continue;
                }

                MedicalRecord[] records =
                    clinic.MedicalRecords.GetByDoctor(doctorId);

                clinic.MedicalRecords.DisplayList(records);
            }
            else
            {
                Console.WriteLine("Невідомий пункт меню.");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine(
                "Введіть число у правильному форматі.");
            clinic.Logger.LogWarning(
                "Помилка введення: некоректний формат числа.");
        }
        catch (OverflowException)
        {
            Console.WriteLine(
                "Введене число завелике.");
            clinic.Logger.LogWarning(
                "Помилка введення: число завелике.");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(
                $"Помилка: {ex.Message}");
            clinic.Logger.LogWarning(
                $"Помилка введення: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(
                $"Помилка: {ex.Message}");
            clinic.Logger.LogWarning(
                $"Помилка введення: {ex.Message}");
        }
    }
}

    public static void TestGrowablePatientManager()
    {
        Console.WriteLine();
        Console.WriteLine(
            "=== Тест GrowablePatientManager ===");

        GrowablePatientManager manager =
            new GrowablePatientManager();

        Console.WriteLine(
            "Додаємо пацієнтів одного за одним...");

        int firstId = 0;

        for (int i = 1; i <= 20; i++)
        {
            Patient patient =
                new Patient(
                    "Тест",
                    $"Пацієнт{i}");

            manager.Add(patient);

            if (i == 1)
            {
                firstId = patient.Id;
            }

            Console.WriteLine(
                $"Додано [{patient.Id}]. Розмір: {manager.Count} / {manager.Capacity}");
        }

        Console.WriteLine();
        Console.WriteLine("Тест пошуку:");

        int existingId = firstId + 9;

        Patient? found =
            manager.FindById(existingId);

        if (found != null)
        {
            Console.WriteLine(
                $"FindById({existingId}) -> {found.FullName}");
        }
        else
        {
            Console.WriteLine(
                $"FindById({existingId}) -> не знайдено");
        }

        int missingId = 999;

        Patient? missing =
            manager.FindById(missingId);

        if (missing != null)
        {
            Console.WriteLine(
                $"FindById({missingId}) -> {missing.FullName}");
        }
        else
        {
            Console.WriteLine(
                $"FindById({missingId}) -> не знайдено");
        }

        Console.WriteLine();
        Console.WriteLine("Порівняння:");
        Console.WriteLine(
            "PatientManager:         100 місць (фіксовано)");
        Console.WriteLine(
            $"GrowablePatientManager: {manager.Capacity} місць (зросте при потребі)");

        Console.WriteLine();
    }

    public static void PatientsMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Пацієнти ===");
            Console.WriteLine("1. Показати всіх");
            Console.WriteLine("2. Додати пацієнта");
            Console.WriteLine("3. Знайти за ім'ям");
            Console.WriteLine("4. Видалити за ID");
            Console.WriteLine("5. Статистика");
            Console.WriteLine("0. Назад");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine()!;

            try
            {
                if (choice == "0" || choice == null)
                {
                    break;
                }

                if (choice == "1")
                {
                    clinic.Patients.DisplayAll();
                }
                else if (choice == "2")
                {
                    Console.Write("Ім'я: ");
                    string firstName =
                        Console.ReadLine()!;

                    Console.Write("Прізвище: ");
                    string lastName =
                        Console.ReadLine()!;

                    Console.Write("Рік народження: ");
                    int year =
                        int.Parse(Console.ReadLine()!);

                    Console.Write("Місяць народження: ");
                    int month =
                        int.Parse(Console.ReadLine()!);

                    Console.Write("День народження: ");
                    int day =
                        int.Parse(Console.ReadLine()!);

                    Console.WriteLine("Група крові:");
                    Console.WriteLine("0. Unknown");
                    Console.WriteLine("1. APositive");
                    Console.WriteLine("2. ANegative");
                    Console.WriteLine("3. BPositive");
                    Console.WriteLine("4. BNegative");
                    Console.WriteLine("5. ABPositive");
                    Console.WriteLine("6. ABNegative");
                    Console.WriteLine("7. OPositive");
                    Console.WriteLine("8. ONegative");
                    Console.Write("Ваш вибір: ");

                    int bloodTypeNumber =
                        int.Parse(Console.ReadLine()!);

                    BloodType bloodType =
                        (BloodType)bloodTypeNumber;

                    Console.Write("Телефон: ");
                    string phone =
                        Console.ReadLine()!;

                    Patient patient =
                        new Patient(
                            firstName,
                            lastName,
                            new DateTime(
                                year,
                                month,
                                day),
                            bloodType,
                            phone);

                    clinic.Patients.Add(patient);
                }
                else if (choice == "3")
                {
                    Console.Write(
                        "Введіть ім'я або прізвище: ");

                    string name =
                        Console.ReadLine()!;

                    Patient[] found =
                        clinic.Patients.FindByName(name);

                    if (found.Length == 0)
                    {
                        Console.WriteLine(
                            "Пацієнтів не знайдено.");
                    }
                    else
                    {
                        for (int i = 0;
                             i < found.Length;
                             i++)
                        {
                            Console.WriteLine(
                                found[i]);
                        }
                    }
                }
                else if (choice == "4")
                {
                    Console.Write(
                        "Введіть ID: ");

                    int id =
                        int.Parse(Console.ReadLine()!);

                    bool removed =
                        clinic.Patients.Remove(id);

                    if (removed)
                    {
                        Console.WriteLine(
                            "Пацієнта видалено.");
                    }
                    else
                    {
                        Console.WriteLine(
                            "Пацієнта не знайдено.");
                    }
                }
                else if (choice == "5")
                {
                    clinic.Patients.DisplayStats();
                }
                else
                {
                    Console.WriteLine(
                        "Невідомий пункт меню.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine(
                    "Введіть число у правильному форматі.");
                clinic.Logger.LogWarning(
                    "Помилка введення: некоректний формат числа.");
            }
            catch (OverflowException)
            {
                Console.WriteLine(
                    "Введене число завелике.");
                clinic.Logger.LogWarning(
                    "Помилка введення: число завелике.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(
                    $"Помилка: {ex.Message}");
                clinic.Logger.LogWarning(
                    $"Помилка введення: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(
                    $"Помилка: {ex.Message}");
                clinic.Logger.LogWarning(
                    $"Помилка введення: {ex.Message}");
            }
        }
    }

    public static void DoctorsMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Лікарі ===");
            Console.WriteLine("1. Показати всіх");
            Console.WriteLine("2. Додати лікаря");
            Console.WriteLine(
                "3. Знайти за спеціальністю");
            Console.WriteLine("4. Видалити за ID");
            Console.WriteLine("5. Вільні години лікаря");
            Console.WriteLine("6. Статистика");
            Console.WriteLine("0. Назад");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine()!;

            try
            {
                if (choice == "0" || choice == null)
                {
                    break;
                }

                if (choice == "1")
                {
                    clinic.Doctors.DisplayAll();
                }
                else if (choice == "2")
                {
                    Console.Write("Ім'я: ");
                    string firstName =
                        Console.ReadLine()!;

                    Console.Write("Прізвище: ");
                    string lastName =
                        Console.ReadLine()!;

                    Console.WriteLine("Спеціальність:");
                    Console.WriteLine("0. General");
                    Console.WriteLine("1. Cardiology");
                    Console.WriteLine("2. Neurology");
                    Console.WriteLine("3. Pediatrics");
                    Console.WriteLine("4. Surgery");
                    Console.WriteLine("5. Orthopedics");
                    Console.WriteLine("6. Dermatology");
                    Console.WriteLine("7. Emergency");
                    Console.Write("Ваш вибір: ");

                    int specialityNumber =
                        int.Parse(Console.ReadLine()!);

                    Speciality speciality =
                        (Speciality)specialityNumber;

                    Console.Write(
                        "Номер ліцензії: ");
                    string licenseNumber =
                        Console.ReadLine()!;

                    Console.Write("Телефон: ");
                    string phone =
                        Console.ReadLine()!;

                    Console.Write(
                        "Початок робочого дня (0-23): ");
                    int workStartHour =
                        int.Parse(Console.ReadLine()!);

                    Console.Write(
                        "Кінець робочого дня (1-24): ");
                    int workEndHour =
                        int.Parse(Console.ReadLine()!);

                    Doctor doctor =
                        new Doctor(
                            firstName,
                            lastName,
                            speciality,
                            licenseNumber,
                            phone);

                    doctor.Schedule =
                        new WorkSchedule(
                            workStartHour,
                            workEndHour);

                    clinic.Doctors.Add(doctor);
                    clinic.Logger.LogInfo(
                        $"Додано лікаря #{doctor.Id}: {doctor.FullName}");
                }
                else if (choice == "3")
                {
                    Console.Write(
                        "Введіть спеціальність: ");

                    string speciality =
                        Console.ReadLine()!;

                    Doctor[] found =
                        clinic.Doctors
                            .FindBySpeciality(
                                speciality);

                    if (found.Length == 0)
                    {
                        Console.WriteLine(
                            "Лікарів не знайдено.");
                    }
                    else
                    {
                        for (int i = 0;
                             i < found.Length;
                             i++)
                        {
                            Console.WriteLine(
                                found[i]);
                        }
                    }
                }
                else if (choice == "4")
                {
                    Console.Write(
                        "Введіть ID: ");

                    int id =
                        int.Parse(Console.ReadLine()!);

                    bool removed =
                        clinic.Doctors.Remove(id);

                    if (removed)
                    {
                        Console.WriteLine(
                            "Лікаря видалено.");
                    }
                    else
                    {
                        Console.WriteLine(
                            "Лікаря не знайдено.");
                    }
                }
                else if (choice == "5")
                {
                    Console.Write("ID лікаря: ");

                    if (!int.TryParse(Console.ReadLine(), out int doctorId))
                    {
                        Console.WriteLine("Некоректний ID лікаря.");
                        continue;
                    }

                    Doctor? doctor = clinic.Doctors.FindById(doctorId);

                    if (doctor == null)
                    {
                        Console.WriteLine("Лікаря не знайдено.");
                        continue;
                    }

                    Console.Write("Дата (dd.MM.yyyy): ");

                    if (!DateTime.TryParseExact(
                            Console.ReadLine(),
                            "dd.MM.yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateTime date))
                    {
                        Console.WriteLine("Некоректна дата.");
                        continue;
                    }

                    Console.Write("Скільки слотів: ");

                    if (!int.TryParse(Console.ReadLine(), out int slotCount))
                    {
                        Console.WriteLine("Некоректна кількість слотів.");
                        continue;
                    }

                    ISchedulable schedule = doctor;

                    DateTime[] slots = schedule.GetAvailableSlots(date, slotCount);

                    for (int i = 0; i < slots.Length; i++)
                    {
                        Console.WriteLine(slots[i].ToString("HH:mm"));
                    }
                }
                else if (choice == "6")
                {
                    clinic.Doctors.DisplayStats();
                }
                else
                {
                    Console.WriteLine(
                        "Невідомий пункт меню.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine(
                    "Введіть число у правильному форматі.");
                clinic.Logger.LogWarning(
                    "Помилка введення: некоректний формат числа.");
            }
            catch (OverflowException)
            {
                Console.WriteLine(
                    "Введене число завелике.");
                clinic.Logger.LogWarning(
                    "Помилка введення: число завелике.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(
                    $"Помилка: {ex.Message}");
                clinic.Logger.LogWarning(
                    $"Помилка введення: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(
                    $"Помилка: {ex.Message}");
                clinic.Logger.LogWarning(
                    $"Помилка введення: {ex.Message}");
            }
        }
    }

    public static void AppointmentsMenu(
        Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Записи ===");
            Console.WriteLine(
                "1. Майбутні записи");
            Console.WriteLine(
                "2. Створити запис");
            Console.WriteLine(
                "3. Записи пацієнта");
            Console.WriteLine(
                "4. Записи лікаря");
            Console.WriteLine(
                "5. Записи за датою");
            Console.WriteLine(
                "6. Скасувати запис");
            Console.WriteLine(
                "7. Завершити запис");
            Console.WriteLine(
                "8. Скасувати всі записи пацієнта");
            Console.WriteLine(
                "9. За типом прийому");
            Console.WriteLine("0. Назад");
            Console.Write("Ваш вибір: ");

            string choice =
                Console.ReadLine()!;

            try
            {
                if (choice == "0" || choice == null)
                {
                    break;
                }

                if (choice == "1")
                {
                    Appointment[] found =
                        clinic.Appointments
                            .GetUpcoming();

                    clinic.Appointments
                        .DisplayList(found);
                }
                else if (choice == "2")
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Доступні пацієнти:");

                    clinic.Patients.DisplayAll();

                    Console.WriteLine();
                    Console.WriteLine(
                        "Доступні лікарі:");

                    clinic.Doctors.DisplayAll();

                    Console.Write(
                        "ID пацієнта: ");

                    int patientId =
                        int.Parse(
                            Console.ReadLine()!);

                    Console.Write(
                        "ID лікаря: ");

                    int doctorId =
                        int.Parse(
                            Console.ReadLine()!);

                    Console.Write("Рік: ");
                    int year =
                        int.Parse(
                            Console.ReadLine()!);

                    Console.Write("Місяць: ");
                    int month =
                        int.Parse(
                            Console.ReadLine()!);

                    Console.Write("День: ");
                    int day =
                        int.Parse(
                            Console.ReadLine()!);

                    Console.Write("Година: ");
                    int hour =
                        int.Parse(
                            Console.ReadLine()!);

                    Console.Write("Хвилина: ");
                    int minute =
                        int.Parse(
                            Console.ReadLine()!);

                    Console.Write(
                        "Тривалість у хвилинах: ");

                    int duration =
                        int.Parse(
                            Console.ReadLine()!);

                    DateTime scheduledAt =
                        new DateTime(
                            year,
                            month,
                            day,
                            hour,
                            minute,
                            0);

                    clinic.Appointments.Book(
                        patientId,
                        doctorId,
                        scheduledAt,
                        duration);
                }
                else if (choice == "3")
                {
                    clinic.Patients.DisplayAll();

                    Console.Write(
                        "ID пацієнта: ");

                    int patientId =
                        int.Parse(
                            Console.ReadLine()!);

                    Appointment[] found =
                        clinic.Appointments
                            .GetByPatient(
                                patientId);

                    clinic.Appointments
                        .DisplayList(found);
                }
                else if (choice == "4")
                {
                    clinic.Doctors.DisplayAll();

                    Console.Write(
                        "ID лікаря: ");

                    int doctorId =
                        int.Parse(
                            Console.ReadLine()!);

                    Appointment[] found =
                        clinic.Appointments
                            .GetByDoctor(doctorId);

                    clinic.Appointments
                        .DisplayList(found);
                }
                else if (choice == "5")
                {
                    Console.Write("Рік: ");
                    int year =
                        int.Parse(
                            Console.ReadLine()!);

                    Console.Write("Місяць: ");
                    int month =
                        int.Parse(
                            Console.ReadLine()!);

                    Console.Write("День: ");
                    int day =
                        int.Parse(
                            Console.ReadLine()!);

                    Appointment[] found =
                        clinic.Appointments
                            .GetByDate(
                                year,
                                month,
                                day);

                    clinic.Appointments
                        .DisplayList(found);
                }
                else if (choice == "6")
                {
                    Console.Write(
                        "ID запису: ");

                    int id =
                        int.Parse(
                            Console.ReadLine()!);

                    Console.Write(
                        "Причина скасування: ");

                    string reason =
                        Console.ReadLine()!;

                    bool cancelled =
                        clinic.Appointments
                            .Cancel(id, reason);

                    if (cancelled)
                    {
                        Console.WriteLine(
                            "Запис скасовано.");
                    }
                    else
                    {
                        Console.WriteLine(
                            "Запис не знайдено або його вже завершено/скасовано.");
                    }
                }
                else if (choice == "7")
                {
                    Console.Write(
                        "ID запису: ");

                    int id =
                        int.Parse(
                            Console.ReadLine()!);

                    bool completed =
                        clinic.Appointments
                            .Complete(id);

                    if (completed)
                    {
                        Console.WriteLine(
                            "Запис завершено.");
                    }
                    else
                    {
                        Console.WriteLine(
                            "Запис не знайдено або його вже завершено/скасовано.");
                    }
                }
                else if (choice == "8")
                {
                    Console.Write("ID пацієнта: ");

                    int patientId = int.Parse(Console.ReadLine()!);

                    Console.Write("Причина (Enter — без причини): ");
                    string reason = Console.ReadLine() ?? "";

                    Appointment[] appointments =
                        clinic.Appointments.GetByPatient(patientId);

                    int cancelledCount =
                        clinic.Appointments.CancelAll(appointments, reason);

                    Console.WriteLine($"Скасовано записів: {cancelledCount}");
                }
                
                else if (choice == "9")
                {
                    Console.WriteLine("1. Термінові");
                    Console.WriteLine("2. Консультації спеціаліста");
                    Console.WriteLine("3. Звичайні");
                    Console.Write("Оберіть: ");

                    string? typeChoice = Console.ReadLine();

                    Appointment[] found;

                    if (typeChoice == "1")
                    {
                        found = clinic.Appointments.GetUrgent();
                    }
                    else if (typeChoice == "2")
                    {
                        found = clinic.Appointments.GetSpecialist();
                    }
                    else if (typeChoice == "3")
                    {
                        found = clinic.Appointments.GetRegular();
                    }
                    else
                    {
                        Console.WriteLine("Невідомий тип прийому.");
                        continue;
                    }

                    clinic.Appointments.DisplayList(found);
                }
                else
                {
                    Console.WriteLine(
                        "Невідомий пункт меню.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine(
                    "Введіть число у правильному форматі.");
                clinic.Logger.LogWarning(
                    "Помилка введення: некоректний формат числа.");
            }
            catch (OverflowException)
            {
                Console.WriteLine(
                    "Введене число завелике.");
                clinic.Logger.LogWarning(
                    "Помилка введення: число завелике.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(
                    $"Помилка: {ex.Message}");
                clinic.Logger.LogWarning(
                    $"Помилка введення: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(
                    $"Помилка: {ex.Message}");
                clinic.Logger.LogWarning(
                    $"Помилка введення: {ex.Message}");
            }
        }
    }
    
    public static void SeedMedicalRecords(Clinic clinic)
    {
        // Пацієнт #1 — два діагнози
        clinic.MedicalRecords.Add(new Diagnosis(
            1,
            1,
            DateTime.Today.AddDays(-30),
            "I10",
            "Гіпертонічна хвороба",
            true));

        clinic.MedicalRecords.Add(new Diagnosis(
            1,
            1,
            DateTime.Today.AddDays(-5),
            "J06.9",
            "Гострий ринофарингіт"));

        // Пацієнт #1 — аналіз у нормі
        clinic.MedicalRecords.Add(new LabResult(
            1,
            1,
            DateTime.Today.AddDays(-10),
            "Гемоглобін",
            145,
            "г/л",
            "120-160",
            true));

        // Пацієнт #1 — аналіз поза нормою
        clinic.MedicalRecords.Add(new LabResult(
            1,
            1,
            DateTime.Today.AddDays(-8),
            "Холестерин",
            6.2,
            "ммоль/л",
            "< 5.2",
            false));

        // Пацієнт #1 — активний рецепт
        clinic.MedicalRecords.Add(new Prescription(
            1,
            1,
            DateTime.Today.AddDays(-5),
            "Лізиноприл",
            "10 мг",
            30,
            "1 раз на добу вранці"));

        // Пацієнт #2 — завершений рецепт
        clinic.MedicalRecords.Add(new Prescription(
            2,
            2,
            DateTime.Today.AddDays(-40),
            "Амоксицилін",
            "500 мг",
            10));

        // Записи ще для інших пацієнтів
        clinic.MedicalRecords.Add(new Diagnosis(
            2,
            2,
            DateTime.Today.AddDays(-15),
            "K29.7",
            "Гастрит"));

        clinic.MedicalRecords.Add(new LabResult(
            3,
            3,
            DateTime.Today.AddDays(-3),
            "Глюкоза",
            4.8,
            "ммоль/л",
            "3.9-5.5",
            true));
    }
}