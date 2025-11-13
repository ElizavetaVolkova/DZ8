namespace FileDZ8.Classes
{
    internal class Employee
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string FullName => ($"{Name} {Surname}");
        public Guid Id { get; } = Guid.NewGuid();
        public Employee(string name, string surname)
        {
            Name = name;
            Surname = surname;
        }
        public override string ToString() => FullName;
    }
}
