using FileDZ8.Classes;
namespace FileDZ8
{
    class Program
    {
       
        static void Main(string[] args)
        {
            var today = DateTime.Today;
            Console.WriteLine("==========Задание 'Task Manager'==========");
            List<Employee> team = new List<Employee>
            {
                new Employee("Алексей", "Иванов"),
                new Employee("Мария", "Петрова"),
                new Employee("Иван", "Сидоров"),
                new Employee("Елена", "Кузнецова"),
                new Employee("Дмитрий", "Смирнов"),
                new Employee("Ольга", "Павлова"),
                new Employee("Николай", "Егоров"),
                new Employee("Анна", "Лебедева"),
                new Employee("Павел", "Морозов"),
                new Employee("Татьяна", "Васильева")
            };
            Console.WriteLine("Создана команда сотрудников:");
            foreach (var u in team)
                Console.WriteLine($" - {u.FullName}");
            var initiator = team[0];
            var lead = team[1];
            var project = new Project(
                "Разработка Task Manager",
                today,
                today.AddDays(30),
                initiator,
                lead
            );
            for (int i = 2; i < team.Count; i++)
            {
                var employee = team[i];
                var task = new FileDZ8.Classes.Task($"Задача #{i - 1}", today, today.AddDays(5), initiator, employee);
                project.AddTask(task);
            }
            project.StartExecution();
            foreach (var task in project.Tasks)
            {
                task.TakeInWork();
                task.SubmitReport("Отчёт выполнен");
                task.ApproveReport();
            }
            project.CheckForClosure();
            project.ShowSummary();
        }
    }
}
    
