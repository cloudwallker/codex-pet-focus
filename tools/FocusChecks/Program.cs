using CodexPetFocus.Core;

var day = new DateOnly(2026, 1, 5); // Monday
var engine = new FocusEngine(new FocusData());
var tasks = engine.AddPlan("Read\nReview\nRest", day);
var prior = engine.AddPlan("Carry", day.AddDays(-1)).Single();
void Record(FocusTask task, int offset, int seconds) =>
    engine.Data.Slices.Add(new TimeSlice {
        TaskId = task.Id, Date = day.AddDays(offset), DurationTicks = TimeSpan.FromSeconds(seconds).Ticks
    });

Record(prior, -1, 90);
Record(prior, 0, 15);
Record(tasks[0], 0, 30);
Record(tasks[0], 0, 5);
Record(tasks[1], 0, 0);
Record(tasks[1], 1, 12);
var summary = engine.Summarize(day, tasks.Select(t => t.Id));
if (summary.TimedTasks != 2 || summary.Daily != TimeSpan.FromSeconds(50) || summary.Weekly != summary.Daily)
    throw new InvalidOperationException("Daily scope or distinct task count changed.");
if (summary.TaskTotals.Count != tasks.Count || tasks.Any(t => summary.TaskTotals[t.Id] != engine.TaskTime(t.Id)))
    throw new InvalidOperationException("Lifetime row totals must include every recorded day.");
if (engine.Summarize(day.AddDays(1), []).Weekly != TimeSpan.FromSeconds(62))
    throw new InvalidOperationException("A hidden task still contributes to the week.");
if (engine.Summarize(day.AddDays(2), []).TimedTasks != 0 || engine.Data.Slices.Count != 6)
    throw new InvalidOperationException("Empty days and read-only snapshots must be stable.");
Console.WriteLine("Focus summary checks passed.");
