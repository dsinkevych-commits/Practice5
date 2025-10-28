namespace PracticeWork6.Task1
{
    public sealed class Detal : Vyrib
    {
        public Detal(string name, int year) : base(name, year) { }

        public override string Zamina() => $"Деталь «{Name}» замінюється за 15 хв.";
        public override string Type() => "Деталь";
    }
}