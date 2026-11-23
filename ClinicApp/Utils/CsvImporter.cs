using System.Globalization;
using System.Text;
using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Utils;

public class CsvImporter
{
    private const int FieldCount = 5;

    // Формат: FirstName,LastName,DateOfBirth,BloodType,Phone; перший рядок — заголовок.
    public ImportResult ImportPatients(Clinic clinic, string filePath)
    {
        ImportResult result = new ImportResult();

        if (!File.Exists(filePath))
        {
            result.AddError(0, $"Файл не знайдено: {filePath}");
            return result;
        }

        string[] lines;

        try
        {
            lines = File.ReadAllLines(filePath, Encoding.UTF8);
        }
        catch (IOException ex)
        {
            result.AddError(0, $"Не вдалося прочитати файл: {ex.Message}");
            return result;
        }
        catch (UnauthorizedAccessException ex)
        {
            result.AddError(0, $"Немає доступу до файлу: {ex.Message}");
            return result;
        }

        // i = 1: рядок 0 — заголовок.
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            // try/catch навколо одного рядка: помилка в ньому не зупиняє решту імпорту.
            try
            {
                Patient patient = ParsePatient(lines[i]);

                clinic.Patients.Add(patient);
                result.AddSuccess();
            }
            catch (FormatException ex)
            {
                result.AddError(i + 1, ex.Message);
            }
            catch (ArgumentException ex)
            {
                // Валідація Patient кидає ArgumentException з " (Parameter '...')" у кінці повідомлення.
                result.AddError(i + 1, ex.Message.Replace($" (Parameter '{ex.ParamName}')", ""));
            }
        }

        return result;
    }

    private static Patient ParsePatient(string line)
    {
        string[] parts = line.Split(',');

        if (parts.Length != FieldCount)
        {
            throw new FormatException(
                $"Рядок має {parts.Length} {FieldsWord(parts.Length)} замість {FieldCount}.");
        }

        for (int i = 0; i < parts.Length; i++)
        {
            parts[i] = parts[i].Trim();
        }

        if (parts[0].Length == 0)
        {
            throw new FormatException("Ім'я не може бути порожнім.");
        }

        if (parts[1].Length == 0)
        {
            throw new FormatException("Прізвище не може бути порожнім.");
        }

        DateTime dateOfBirth;

        try
        {
            dateOfBirth = DateTime.ParseExact(
                parts[2],
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            throw new FormatException(
                $"Некоректна дата народження '{parts[2]}' (очікується дд.мм.рррр).");
        }

        // IsDefined відсікає і невідомі назви, і числа на кшталт "99", які Enum.Parse пропустив би.
        if (!Enum.IsDefined(typeof(BloodType), parts[3]))
        {
            throw new FormatException($"Невідома група крові '{parts[3]}'.");
        }

        BloodType bloodType = (BloodType)Enum.Parse(typeof(BloodType), parts[3]);

        // Конструктор Patient сам перевіряє довжину імені, дату і телефон.
        return new Patient(parts[0], parts[1], dateOfBirth, bloodType, parts[4]);
    }

    private static string FieldsWord(int count)
    {
        if (count % 100 >= 11 && count % 100 <= 19)
        {
            return "полів";
        }

        int lastDigit = count % 10;

        if (lastDigit == 1)
        {
            return "поле";
        }

        if (lastDigit >= 2 && lastDigit <= 4)
        {
            return "поля";
        }

        return "полів";
    }
}
