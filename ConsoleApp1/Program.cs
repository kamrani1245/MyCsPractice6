//mohadese 
//yek barname benevisid ke dastmozd yek kargar ra hesab konad
Console.Clear();
try
{
    await Task.Delay(1000);
    Console.ForegroundColor = ConsoleColor.Green;
    Console.BackgroundColor = ConsoleColor.Gray;
    Console.Write("Saat: ");
    var saat = Convert.ToInt32(Console.ReadLine());
    var hoghogh = saat * 3.5;
    Console.WriteLine($"Hoghogh={hoghogh}");
    if (hoghogh < 100)
    {
        Console.WriteLine("Maliat nadarad");
        Console.WriteLine($"Hoghogh={hoghogh}");
    }
    if (hoghogh >= 100 && hoghogh < 200)
    {
        var maliat1 = (hoghogh - 100) * 5 / 100;
        Console.WriteLine($"Maliat1={maliat1}");
        var hoghogh1 = hoghogh - maliat1;
        Console.WriteLine($"Hoghogh1={hoghogh1}");
    }
    if (hoghogh >= 200)
    {
        var maliat2 = (hoghogh - 200) * 9 / 100;
        Console.WriteLine($"Maliat2={maliat2}");
        var hoghogh2 = hoghogh - maliat2;
        Console.WriteLine($"Hoghogh2={hoghogh2}");
    }
}
catch (FormatException)
{
    Console.WriteLine($"Man adadam na reshte hajagha 😶‍🌫️😮");
}
catch (OverflowException)
{
    Console.WriteLine($"Man anghar bozorg nistam 🤦🏻‍♀️");
}
catch
{
    Console.WriteLine($"(⌐■_■)Nakon en karo(▀̿Ĺ̯▀̿ ̿)");
}
finally
{
    Console.WriteLine($"Dost kobe man sabor bash༼ つ ◕_◕ ༽つ");
}
Console.WriteLine("Damet garm🌝");