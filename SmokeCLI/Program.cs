using SmokeCLI;

internal class Program
{
    private static void Main(string[] args)
    {
        const string SmokeTxt = "..\\..\\..\\Data\\smoking.txt";
        const string WalesTxt = "..\\..\\..\\Data\\wales.txt";
        List<Resident> residents = [];

        using StreamReader sr = new StreamReader(SmokeTxt);
        _ =sr.ReadLine();

        int idCounter = 1;
        while (!sr.EndOfStream)
        {
            residents.Add(new(idCounter, sr.ReadLine()!));
            idCounter++;
        }

        Console.WriteLine("5. feladat:");
        for (int i = 0; i < 10; i++) Console.WriteLine(residents[i]);

        Console.WriteLine("6. feladat:");
        var f6a = residents.Where(
            r => r.Smoke == "Yes" &&
            r.Nationality.NationalityName == "British" &&
            r.MaritalStatus == "Married" &&
            r.Gender == "Male" &&
            r.GrossIncome.Contains(" to "));

        var f6b = f6a.MaxBy(r => int.Parse(r.GrossIncome.Split(" to ")[1]));
        foreach (var r in f6a)
        {
            Console.WriteLine($"{r}\n");
        }

        Console.WriteLine($"\nLeszűrt lakosok max jovedelme {f6b}");

        Console.WriteLine("7.feladat");

        var f7 = residents.Where(
            r => r.Smoke == "No" &&
            r.Age >= 25 && r.Age <= 30 &&
            r.Region == "Wales")
            .OrderByDescending(a => a.Age)
            .Select(r => new { r.Age, r.Gender, r.Qualification });

        using StreamWriter sw = new(WalesTxt, false);
        foreach (var obj in f7)
        {
            sw.WriteLine($"{obj.Age} {obj.Gender} {obj.Qualification}");
        }

        Console.WriteLine($"\n{WalesTxt} kész!");

    }
}