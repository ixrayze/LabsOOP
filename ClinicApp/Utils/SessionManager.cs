using System.Globalization;
using System.Text;
using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Utils;

public class SessionManager
{
    private const string PatientsSection = "[PATIENTS]";
    private const string EndSection = "[END]";

    private readonly string _sessionPath;

    public SessionManager(string sessionPath = "session.dat")
    {
        _sessionPath = sessionPath;
    }

    public bool Exists()
    {
        return File.Exists(_sessionPath);
    }

    // Перезаписує файл (false у StreamWriter): [PATIENTS], рядок на пацієнта, [END].
    public void Save(Clinic clinic)
    {
        Patient[] patients = clinic.Patients.GetAll();

        using StreamWriter writer = new StreamWriter(_sessionPath, false, Encoding.UTF8);

        writer.WriteLine(PatientsSection);

        for (int i = 0; i < patients.Length; i++)
        {
            Patient p = patients[i];

            writer.WriteLine(
                $"{p.FirstName},{p.LastName},{p.DateOfBirth:dd.MM.yyyy}," +
                $"{p.BloodType},{p.Phone}");
        }

        writer.WriteLine(EndSection);
    }

    public int Load(Clinic clinic)
    {
        if (!Exists())
        {
            return 0;
        }

        string[] lines = File.ReadAllLines(_sessionPath, Encoding.UTF8);

        // Поточна секція визначає, як читати наступні рядки; до першої секції — нічого.
        string section = "";
        int added = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();

            if (line.Length == 0)
            {
                continue;
            }

            if (line.StartsWith("["))
            {
                section = line;
                continue;
            }

            if (section != PatientsSection)
            {
                continue;
            }

            // Пошкоджений рядок пропускаємо: краще завантажити 9 з 10 пацієнтів, ніж впасти.
            try
            {
                Patient patient = ParsePatient(line);

                if (!IsAlreadyAdded(clinic, patient))
                {
                    clinic.Patients.Add(patient);
                    added++;
                }
            }
            catch (FormatException)
            {
            }
            catch (ArgumentException)
            {
            }
        }

        return added;
    }

    private static Patient ParsePatient(string line)
    {
        string[] parts = line.Split(',');

        if (parts.Length != 5)
        {
            throw new FormatException("Некоректна кількість полів.");
        }

        DateTime dateOfBirth = DateTime.ParseExact(
            parts[2],
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture);

        BloodType bloodType = (BloodType)Enum.Parse(typeof(BloodType), parts[3]);

        return new Patient(parts[0], parts[1], dateOfBirth, bloodType, parts[4]);
    }

    // Той самий пацієнт = те саме ім'я, прізвище і дата народження (Id при завантаженні нові).
    private static bool IsAlreadyAdded(Clinic clinic, Patient candidate)
    {
        Patient[] patients = clinic.Patients.GetAll();

        for (int i = 0; i < patients.Length; i++)
        {
            if (patients[i].FirstName == candidate.FirstName &&
                patients[i].LastName == candidate.LastName &&
                patients[i].DateOfBirth.Date == candidate.DateOfBirth.Date)
            {
                return true;
            }
        }

        return false;
    }
}
