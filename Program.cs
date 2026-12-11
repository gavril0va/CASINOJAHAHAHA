int cash = 11037;
int redBlackCount  = 0; // красно черное
int coinCount = 0; // монетка
int debtLimit = -5000;

Random r = new Random();

Console.WriteLine("$$$ ВАС ПРИВЕТСТВУЕТ АБСОЛЮТНО ЧЕСТНОЕ КАЗИНО ;)$$$");
Console.WriteLine($"$$$ НАЧАЛЬНЫЙ БАЛАНС: {cash}р. $$$");

while (true)
{
    if (cash < debtLimit)
    {
        Console.WriteLine();
        Console.WriteLine("Вас выгнали за долги. Вам осталось два понедельника.");
        break;
    }
    Console.WriteLine();
    Console.WriteLine($"Ваш баланс: {cash}");
    Console.WriteLine("-------------------");
    Console.WriteLine("       ИГРЫ        ");
    Console.WriteLine("1 - Красное/Чёрное (при победе вы получаете ставку × 2!)");
    Console.WriteLine("2 - Монетка");
    Console.WriteLine("0 - ВЫХОД");
    Console.WriteLine("--------------------");
    Console.Write("Выбирайте:");
    string choice = Console.ReadLine() ?? "";

    if (choice == "0") break;

    Console.WriteLine("Ваша ставка: ");
    string input = Console.ReadLine() ?? "";
    if (!int.TryParse(input, out int bet) || bet <=0)
    {
        Console.WriteLine("Ошибка ставки...");
        continue;
    }

if (choice == "1")
{
    redBlackCount++;
    Console.Write("1 = красное, 2 = черное. Вы выбрали..... ");
    string s = Console.ReadLine() ?? "";
    if (!int.TryParse(s, out int userColor) || (userColor != 1 && userColor != 2))
    {
        Console.WriteLine("Ставка не сыграла. Сорян)");
        continue;
    }
    int color = userColor;
    if (r.Next(100) >= 5) color = 3 - userColor;
    if (color == 1) Console.WriteLine("Выпало: красное");
    else Console.WriteLine("Выпало: чёрное");

    if (color == userColor)
    {
        cash += bet * 2;
        Console.WriteLine($"Выигрыш! +{bet * 2}");
    }
    else
    {
        cash -= bet;
        Console.WriteLine($"Проигрыш! -{bet}");
    }
}
else if (choice == "2")
{
coinCount++;
Console.Write("1 - орёл, 2 - решка: ");
        string s = Console.ReadLine() ?? "";
        if (!int.TryParse(s, out int userSide) || (userSide != 1 && userSide != 2))
        {
            Console.WriteLine("Ошибка ввода. Ставка не сыграла.");
            continue;
        }

        int side = userSide;
        if (r.Next(100) >= 40) side = 3 - userSide;

        if (side == 1) Console.WriteLine("Выпало: орёл");
        else Console.WriteLine("Выпало: решка");

        if (side == userSide)
        {
            cash += bet;
            Console.WriteLine($"Выигрыш! +{bet}");
        }
        else
        {
            cash -= bet;
            Console.WriteLine($"Проигрыш! -{bet}");
        }
    }
    else
    {
        Console.WriteLine("Нет такой игры.");
    }
}

Console.WriteLine();
Console.WriteLine("-+-+- Статистика +-+-+");
Console.WriteLine($"Красное/Чёрное: {redBlackCount}");
Console.WriteLine($"Монетка: {coinCount}");
Console.WriteLine($"Итоговый баланс: {cash}");