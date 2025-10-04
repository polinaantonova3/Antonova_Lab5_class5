//#1
void SayHello()
{
    Console.WriteLine("Hello");
}
SayHello();
void SayHello2() => Console.WriteLine("Hello");
Console.Write("Введите ваше имя: ");
string name = Console.ReadLine();
Console.Write("Введите ваш язык: ");
string language = Console.ReadLine().ToLower();
void SayHelloru() => Console.WriteLine($"Привет, {name}!");
void SayHelloen() => Console.WriteLine($"Hello, {name}!");
void SayHellode() => Console.WriteLine($"Guten Tag, {name}!");
switch (language)
{
    case "английский": SayHelloen(); break;
    case "русский": SayHelloru(); break;
    case "немецкий": SayHellode(); break;
    default: Console.WriteLine("Язык не найден!"); break;
}
void Game()
{
    string myGame = "GTA V";
    Console.WriteLine(myGame);
}
Game();
void Print(string message)
{
    Console.WriteLine(message);
}
Print("Привет");
Console.WriteLine("Как тебя зовут?");
Console.WriteLine("Введите своё имя: ");
string name1 = Console.ReadLine();
Print($"Твоё имя: {name1}");
void Sum(int x, int y)
{
    int result = x + y;
    Console.WriteLine(result);
}
Sum(12, 12);
int x = int.Parse(Console.ReadLine());
int y = int.Parse(Console.ReadLine());
Sum(x, y);
void PrintPerson(string personName = "None", int age = 18, string vuz = "None")
{
    Console.WriteLine($"Имя: {personName}, возраст: {age}, вуз: {vuz}");
}
PrintPerson("Nastya", 20, "VF Volgu");
PrintPerson(vuz: "VF Volgu", age: 20, personName: "Nastya");
PrintPerson();
//#2
string GetMessage()
{
    return "Hello";
}
int GetNumbrr() => 10;
var result = GetNumbrr();
Console.WriteLine(GetMessage());
Console.WriteLine(result);
int Sum1(int a, int b)
{
    return a + b;
}
Sum1(10, 20);
Console.WriteLine(Sum1(34, 35));
Console.Write("Введите число: ");
int number = Convert.ToInt32(Console.ReadLine());
void CheckValue(int number)
{
    if (number < 0)
    {
        Console.WriteLine("Otric");
        return;
    }
    Console.WriteLine("Poloshit");
}
CheckValue(number);
//#3
Random random = new Random();
int number1 = random.Next(0, 100);
Console.WriteLine(number1);
//#4
void ShowWelcome() => Console.WriteLine("Здравствуйте");
void ShowBye() => Console.WriteLine("Пока");
string GetWeather()
{
    string[] weather = ["Sunny", "Cloudy", "Rainy", "Snowy", "Groza"];
    Random random = new Random();
    int index = random.Next(weather.Length);
    return weather[index];
}
ShowWelcome();
string weat = GetWeather();
Console.WriteLine(weat);
ShowBye();
//#5
int Factorial(int n)
{
    if (n == 1) return 1;
    return n * Factorial(n - 1);
}
Console.WriteLine(Factorial(5));
int factorial = Factorial(n: 4);
int factorial2 = Factorial(n: 5);
int factorial3 = Factorial(n: 6);
Console.WriteLine($"Факториал числа 4: {factorial}");
Console.WriteLine($"Факториал числа 5: {factorial2}");
Console.WriteLine($"Факториал числа 6: {factorial3}");
//#7
void Compare(int[] numbers1, int[] numbers2)
{
    int numbers1Sum = Sum(numbers1);
    int numbers2Sum = Sum(numbers2);
    if (numbers1Sum > numbers2Sum)
        Console.WriteLine("сумма чисел из массива numbers1 больше");
    else if (numbers1Sum < numbers2Sum)
        Console.WriteLine("сумма чисел из массива numbers2 больше");
    else
        Console.WriteLine("суммы чисел обоих массивов равны"); return;
    int Sum(int[] numbers)
    {
        int result = 0;
        foreach (int number in numbers)
            result += number;
        return result;
    }
}
int[] numbers1 = [1, 2, 3];
int[] numbers2 = [3, 4, 5, 6, 7];
Compare(numbers1, numbers2);
int numbers1Sum = 0;
foreach (int number3 in numbers1)
    numbers1Sum += number;
//#8
int Sum2(int[] numbers)
{
    int limit = 0;
    int result = 0;
    foreach (int number in numbers)
    {
        if (IsPassed(number, lim: limit)) result += number;
    }
    return result;
    static bool IsPassed(int number, int lim)
    {
        return number > lim;
    }
}
int[] numbers3 = [-3, -2, -1, 0, 1, 2, 3];
int[] numbers4 = [3, -4, 5, -6, 7];
Console.WriteLine(Sum2(numbers3));
Console.WriteLine(Sum2(numbers4));