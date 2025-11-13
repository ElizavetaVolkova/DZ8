using ProjectStatus;
using TaskStatus;
namespace FileDZ8.Classes
{
    internal class Project
    {
        public string Description { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public Employee Initiator { get; set; }
        public Employee TeamLead { get; set; }
        public Project_Status Status { get; set; }
        public List<Task> Tasks { get; set; }
        public Project(string description, DateTime start, DateTime end, Employee initiator, Employee teamLead)
        {
            Description = description;
            Start = start;
            End = end;
            Initiator = initiator;
            TeamLead = teamLead;
            Tasks = new List<Task>();
            Status = Project_Status.Project;
        }
        public void AddTask(Task task)
        {
            if (Status != Project_Status.Project)
                throw new InvalidOperationException("Добавлять задачи можно только в статусе 'Проект'");
            else
                Tasks.Add(task);
            Console.WriteLine($"Добавлена задача '{task.Description}' исполнителю {task.Executor.FullName}.");
        }
        public void StartExecution()
        {
            if (Status == Project_Status.Project)
            {
                Status = Project_Status.Execution;
                Console.WriteLine($"\nПроект '{Description}' переведён в статус 'Исполнение'");
            }
        }
        public void CheckForClosure()
        {
            bool allDone = true;
            foreach (var task in Tasks)
            {
                if (task.Status != Task_Status.Completed)
                {
                    allDone = false;
                    break;
                }
            }
            if (allDone)
            {
                Status = Project_Status.Closed;
                Console.WriteLine($"\nПроект '{Description}' закрыт");
            }
        }
        public void ChekingForTasks()
        {
            if (Tasks.Count == 0)
            {
                Console.WriteLine("Нельзя начать проект без задач!");
                return;
            }
        }
        public void ShowSummary()
        {
            Console.WriteLine($"\n=== Проект: {Description} ===");
            Console.WriteLine($"Статус: {Status} \nТимлид: {TeamLead.Name} \nИнициатор: {Initiator.FullName}");
            Console.WriteLine("Задачи:");
            foreach (var task in Tasks)
                Console.WriteLine($" - {task}");
        }
    }
}
