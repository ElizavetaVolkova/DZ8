namespace TumakovDZ.Classes
{
    internal class Song
    {
        private string name;     // название песни
        private string author;   // автор песни
        private Song prev;       // связь с предыдущей песней в списке
        public Song()
        {
            name = "Unknown";
            author = "Unknown";
            prev = null;
        }
        public Song(string name, string author)
        {
            this.name = name;
            this.author = author;
            this.prev = null;
        }
        public Song(string name, string author, Song prev)
        {
            this.name = name;
            this.author = author;
            this.prev = prev;
        }
        //Метод для заполнения поля name
        public void SetName(string name)
        {
            this.name = name;
        }
        //Метод для заполнения поля author
        public void SetAuthor(string author)
        {
            this.author = author;
        }
        //Метод для заполнения поля prev
        public void SetPrev(Song prev)
        {
            this.prev = prev;
        }
        //Метод для печати названия песни и ее исполнителя
        public void Print()
        {
            Console.WriteLine($"Песня: {name}, Исполнитель: {author}");
        }
        //Метод, возвращающий название+исполнителя
        public string Title()
        {
            return $"{name} - {author}";
        }
        //Метод, который сравнивает между собой два объекта-песни
        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Song))
                return false;

            Song other = (Song)obj;
            return this.name == other.name && this.author == other.author;
        }
        public override int GetHashCode()
        {
            return (name + author).GetHashCode();
        }
        //Метод для получения информации о предыдущей песне
        public string GetPrevSongInfo()
        {
            if (prev != null)
                return prev.Title();
            else
                return ("Предыдущей песни нет");
        }
    }
}
