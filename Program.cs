Console.WriteLine("Напиши свое имя: ");
string name = Console.ReadLine();
Console.WriteLine($"Привет! Я твой ии ассистент. Могу помочь тебе с различными задачами. {name}! Приятно познакомиться!");
Console.WriteLine("Напиши свой возраст: ");
int age = int.Parse(Console.ReadLine());
if (age < 18)
{
    Console.WriteLine("Ты еще слишком молод! У тебя впереди много интересного!");
}
else
{
    Console.WriteLine("Отлично! Я могу помочь тебе с работой, учебой и многими другими задачами!");
}

Console.WriteLine("Чем я могу тебе помочь? выбери одну из опций:\n 1 - Узнать погоду\n 2 - Рассказать анекдот\n 3 - Дать совет\n 4 - Попрощаться\n Выбери номер варианта(1-4): ");
string choice = Console.ReadLine();
switch (choice)
{
    case "1":
        Console.WriteLine("Погода сегодня солнечная и теплая. Отличный день для прогулки!");
        break;
    case "2":
        Console.WriteLine("Анекдот: Почему программисты любят природу? Потому что там нет багов!");
        break;
    case "3":
        Console.WriteLine("Совет: Всегда ставь перед собой цели и не бойся их достигать!");
        break;
    case "4":
        Console.WriteLine("До свидания! Было приятно пообщаться с тобой!");
        break;
    default:
        Console.WriteLine("Неверный выбор. Пожалуйста, выбери вариант от 1 до 4.");
        break;
}

Console.WriteLine("Спасибо за использование моего ассистента! Если захочешь снова пообщаться, просто запусти программу еще раз!");
