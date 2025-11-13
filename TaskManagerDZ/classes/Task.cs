using TaskStatus;

namespace FileDZ8.Classes
{
    internal class Task
    {
        public string Description { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public Employee Initiator { get; set; }
        public Employee Executor { get; set; }
        public Task_Status Status { get; set; }
        public Report? Report { get; set; }

        public Task(string description, DateTime start, DateTime end, Employee initiator, Employee executor)
        {
            Description = description;
            Start = start;
            End = end;
            Initiator = initiator;
            Executor = executor;
            Status = Task_Status.Assigned;
        }
        public void TakeInWork()
        {
            if (Status == Task_Status.Assigned)
            {
                Status = Task_Status.In_work;
                Console.WriteLine($"{Executor.FullName} взял(а) задачу '{Description}' в работу");
            }
        }
        public void Delegate(Employee newExecutor)
        {
            if (Status == Task_Status.Assigned)
            {
                Console.WriteLine($"{Executor.FullName} делегировал(а) задачу '{Description}' сотруднику {newExecutor.FullName}");
                Executor = newExecutor;
            }
        }
        public void Reject()
        {
            Console.WriteLine($"{Executor.Name} отклонил(а) задачу '{Description}'.");
            Executor = null!;
        }
        public void SubmitReport(string text)
        {
            if (Status == Task_Status.In_work)
            {
                Report = new Report(text, Executor);
                Status = Task_Status.Being_tested;
                Console.WriteLine($"{Executor.FullName} отправил(а) отчёт по задаче '{Description}'.");
            }
        }
        public void ApproveReport()
        {
            if (Status == Task_Status.Being_tested)
            {
                Status = Task_Status.Completed;
                Console.WriteLine($"Отчёт по задаче '{Description}' утверждён инициатором {Initiator.FullName}.");
            }
        }
        public override string ToString()
        {
            string exec = Executor != null ? Executor.Name : "—";
            return $"Задача: {Description}, Исполнитель: {exec}, Статус: {Status}";
        }
    }
}
