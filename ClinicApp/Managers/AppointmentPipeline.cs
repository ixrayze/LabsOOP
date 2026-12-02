using ClinicApp.Models;

namespace ClinicApp.Managers;

// Фасад «опиши умови → опиши дії → запусти»: сам нічого не вміє,
// лише ховає AppointmentFilter і AppointmentProcessor і делегує їм роботу.
public class AppointmentPipeline
{
    private readonly AppointmentFilter _filter;
    private readonly AppointmentProcessor _processor;

    public AppointmentPipeline()
    {
        _filter = new AppointmentFilter();
        _processor = new AppointmentProcessor();
    }

    public AppointmentPipeline Filter(Func<Appointment, bool> predicate)
    {
        _filter.Add(predicate);
        return this;
    }

    public AppointmentPipeline Then(Action<Appointment> action)
    {
        _processor.Run(action);
        return this;
    }

    public int Execute(IEnumerable<Appointment> source)
    {
        // Матеріалізуємо один раз: інакше фільтр виконався б двічі — для обробки і для підрахунку.
        Appointment[] selected = _filter.Apply(source).ToArray();

        _processor.Execute(selected);

        return selected.Length;
    }

    public void Reset()
    {
        _filter.Reset();
        _processor.Clear();
    }
}
