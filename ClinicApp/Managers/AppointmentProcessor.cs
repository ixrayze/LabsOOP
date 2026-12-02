using ClinicApp.Models;

namespace ClinicApp.Managers;

// Накопичує дії над записами і виконує їх усі разом у Execute.
public class AppointmentProcessor
{
    private readonly List<Action<Appointment>> _actions = new List<Action<Appointment>>();

    public AppointmentProcessor Run(Action<Appointment> action)
    {
        _actions.Add(action);
        return this;
    }

    // Нічого не виконує одразу: умова перевіряється пізніше, під час Execute.
    public AppointmentProcessor RunIf(Func<Appointment, bool> predicate, Action<Appointment> action)
    {
        _actions.Add(a =>
        {
            if (predicate(a))
            {
                action(a);
            }
        });

        return this;
    }

    public AppointmentProcessor Combine(Action<Appointment> first, Action<Appointment> second)
    {
        _actions.Add(a =>
        {
            first(a);
            second(a);
        });

        return this;
    }

    // Список дій не очищається сам — повторний Execute виконає їх ще раз (для цього є Clear).
    public void Execute(IEnumerable<Appointment> source)
    {
        foreach (Appointment appointment in source)
        {
            foreach (Action<Appointment> action in _actions)
            {
                action(appointment);
            }
        }
    }

    public void Clear()
    {
        _actions.Clear();
    }
}
