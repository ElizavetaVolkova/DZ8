namespace FileDZ8.Classes
{
    internal class Report
    {
        public string Text { get; set; }
        public DateTime Date { get; set; }
        public Employee Executor { get; set; }
        public Report(string text, Employee executor)
        {
            Text = text;
            Executor = executor;
            Date = DateTime.Now;
        }
        public override string ToString() => ($"Отчёт от {Executor.FullName} ({Date:d}): {Text}");
    }
}
