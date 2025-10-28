namespace PracticeWork6.Task1
{
    public sealed class Mekhanizm : Vyrib
    {
        public Mekhanizm(string name, int year) : base(name, year) { }

        public override string Zamina() => $"Механізм «{Name}» потребує сервісу 2 год.";
        public override string Type() => "Механізм";
    }
}