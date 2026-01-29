void WorkProgram(double price, char loyal, double proc) // функция рассчета скидок а
{
    double procent = 0;
    Console.WriteLine($"Сумма покупки: {price}");
    Console.WriteLine($"Скидка по сумме({proc}%): {price * (proc / 100)}");
    procent += proc;
    if (loyal == '+')
    {
        Console.WriteLine($"Бонус по карте(5%): {price * 0.05}");
        procent += 5;
    }
    else
    {
        Console.WriteLine("Бонус по карте(0%)");
    }
    Console.Write($"----------------\nОбщая скидка: {procent}%\nИтоговая сумма: {price * (1 - procent / 100)}");
}


Console.WriteLine("=====================\nКАЛЬКУЛЯТОР СКИДОК\n=====================");

double price = 0; // получение данных
char loyal = ' ';
Console.Write("Введите сумму покупки: ");
price = Convert.ToDouble(Console.ReadLine());

Console.Write("Есть ли у вас карта лояльности?(+/-): ");
loyal = Convert.ToChar(Console.ReadLine());

Console.WriteLine("=====================\nРАСЧЕТ СКИДКИ\n=====================");

//Условие рассчета скидок
if (price >= 0 && price <= 1000)//dont
{
    WorkProgram(price, loyal, 0);
}
else if (price >= 1001 && price <= 5000)//5%
{
    WorkProgram(price, loyal, 5);
}
else if (price >= 5001 && price <= 10000)//10%
{
    WorkProgram(price, loyal, 10);
}
else if (price > 10000) //15%
{
    WorkProgram(price, loyal, 15);
}