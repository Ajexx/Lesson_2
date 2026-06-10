// Ex 1

//Console.WriteLine("Enter a number (0-100): ");
//int num = int.Parse(Console.ReadLine());

//if (num > 100 || num < 0)
//{
//    Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");
//    return;
//}

//if (num % 3 == 0)
//{
//    Console.WriteLine("Fizz");
//}

//else if (num % 5 == 0)
//{
//    Console.WriteLine("Buzz");
//}

//else if (num % 15 == 0)
//{
//    Console.WriteLine("FizzBuzz");
//}

//else
//{
//    Console.WriteLine("You entered: " + num);
//}

// Ex 2

//Console.WriteLine("Enter a num: ");
//int num = int.Parse(Console.ReadLine());

//Console.WriteLine("Enter a percent: ");
//int per = int.Parse(Console.ReadLine());

//num = num * per / 100;
//Console.WriteLine("Result: " + num);

// Ex 3

//Console.WriteLine("Enter a num: ");
//int num_1 = int.Parse(Console.ReadLine());

//Console.WriteLine("Enter a num: ");
//int num_2 = int.Parse(Console.ReadLine());

//Console.WriteLine("Enter a num: ");
//int num_3 = int.Parse(Console.ReadLine());

//Console.WriteLine("Enter a num: ");
//int num_4 = int.Parse(Console.ReadLine());

//int result = num_1 * 1000 + num_2 * 100 + num_3 * 10 + num_4;

//Console.WriteLine("Result: " + result);

// Ex 4

//Console.WriteLine("Enter a num (6-digit number): ");
//int num = int.Parse(Console.ReadLine());

//int digit_1 = num / 100000;
//int digit_2 = (num / 10000) % 10;
//int digit_3 = (num / 1000) % 10;
//int digit_4 = (num / 100) % 10;
//int digit_5 = (num / 10) % 10;
//int digit_6 = num % 10;

//int result = digit_6 * 100000 + digit_2 * 10000 + digit_3 * 1000 + digit_4 * 100 + digit_5 * 10 + digit_1;

//Console.WriteLine("Reversed number: " + result);

// Ex 5

//Console.WriteLine("1. Temperature convert in Celsius to Fahrenheit");
//Console.WriteLine("2. Temperature convert in Fahrenheit to Celsius");
//Console.WriteLine("Enter your choice (1 or 2): ");
//int choice = int.Parse(Console.ReadLine());

//if (choice == 1 )
//{
//    Console.WriteLine("Enter temperature in Celsius: ");
//    double celsius = double.Parse(Console.ReadLine());
//    double fahrenheit = (9 / 5 * (celsius + 32));
//    Console.WriteLine("Temperature in Fahrenheit: " + fahrenheit);
//}

//else if (choice == 2)
//{
//    Console.WriteLine("Enter temperature in Fahrenheit:");
//    double fahrenheit = double.Parse(Console.ReadLine());
//    double celsius = (5 / 9 * (fahrenheit - 32));
//    Console.WriteLine("Temperature in Celsius: " + celsius);
//}

//else
//{
//    Console.WriteLine("Invalid choice. Please enter 1 or 2.");
//    return;
//}

// Ex 6

//Console.WriteLine("Enter a first num: ");
//int num_1 = int.Parse(Console.ReadLine());

//Console.WriteLine("Enter a second num: ");
//int num_2 = int.Parse(Console.ReadLine());

//if (num_1 > num_2)
//{
//    int temp = num_1;
//    num_1 = num_2;
//    num_2 = temp;

//    while (num_1 <= num_2)
//    {
//        if (num_1 % 2 == 0)
//        {
//            Console.WriteLine(num_1);
//        }
//        num_1++;
//    }
//}
//else if (num_2 > num_1)
//{
//    while (num_1 <= num_2)
//    {
//        if (num_1 % 2 == 0)
//        {
//            Console.WriteLine(num_1);
//        }
//        num_1++;
//    }
//}
//else
//{
//    Console.WriteLine("Both numbers are equal.");
//    return;
//}