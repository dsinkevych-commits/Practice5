using System;

namespace PracticeWork6.Task1
{
    public interface IProductInfo
    {
        string Name { get; set; }
        int Year { get; set; }

        string Zamina(); // повертає опис заміни/ремонту
        string Type();   // повертає тип виробу
    }
}
