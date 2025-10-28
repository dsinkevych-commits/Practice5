namespace PracticeWork6.Task1
{
    public abstract class Vyrib : IProductInfo
    {
        public string Name { get; set; }
        public int Year { get; set; }

        protected Vyrib(string name, int year)
        {
            Name = name;
            Year = year;
        }

        public abstract string Zamina();
        public abstract string Type();

        public override string ToString() => $"{Type()}: {Name} ({Year})";
    }
}