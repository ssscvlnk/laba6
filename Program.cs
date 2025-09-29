//try
//{
//    int x = int.Parse(Console.ReadLine());
//    int y = int.Parse(Console.ReadLine());
//    int res = x / y;
//    Console.WriteLine($"Результат: {res}");
//} catch (DivideByZeroException ex)
//{
//    Console.WriteLine($"Error: {ex.Message}");
//} catch (FormatException ex)
//{
//    Console.WriteLine($"Error: {ex.Message}");
//}catch (Exception ex)
//{
//    Console.WriteLine($"Error: {ex.Message}");
//}
//finally
//{
//    Console.WriteLine("Continue...");
//}
//Console.WriteLine("Конец программы");
//try
//{
//    Console.WriteLine("Введите первое число: ");
//    double num1 = double.Parse(Console.ReadLine());
//    Console.WriteLine("Введите второе число: ");
//    double num2 = double.Parse(Console.ReadLine());
//    Console.WriteLine("Введите операцию(+, *, /, -): ");
//    string? operation = Console.ReadLine();
//    double res = 0;
//    switch (operation)
//    {
//        case "+": res = num1 + num2; break;
//        case "-": res = num1 - num2; break;
//        case "*": res = num1 * num2; break;
//        case "/":
//            if (num2 == 0) throw new DivideByZeroException("Делить на ноль нельзя");
//            res = num1 / num2; break;
//        default: Console.WriteLine("Неизвестная операция"); break;
//    }
//    Console.WriteLine(res);
//} catch(FormatException ex)
//{
//    Console.WriteLine(ex.Message);
//}catch(DivideByZeroException ex)
//{
//    Console.WriteLine(ex.Message);
//}catch(Exception ex)
//{
//    Console.WriteLine(ex.Message);
//} finally
//{
//    Console.WriteLine("Работа калькулятора завершена");
//}
//int num = 12;
//Console.WriteLine(num.ToString());
//Console.WriteLine(num.GetType());
//bool test = true;
//Console.WriteLine(test.ToString());
//DateTime now = DateTime.Now;
//Console.WriteLine(now.ToString());
//object me = new();
//Console.WriteLine(me.ToString());
//int age = int.Parse("12");
//Console.WriteLine(age);
//DateTime birthday = DateTime.Parse("31 May 2005");
//Console.WriteLine(birthday);
//Console.WriteLine($"{birthday:D}");
//string input = Console.ReadLine();
//if(int.TryParse(input, out int res))
//{
//    Console.WriteLine(res);
//} else
//{
//    Console.WriteLine("некорректный результат");
//}

//checked
//{
//    byte num = byte.MaxValue - 1;
//    Console.WriteLine(num);
//    num++;
//    Console.WriteLine(num);
//    num++;
//    Console.WriteLine(num);
//}



//Console.Write("Введите сумму: ");
//string? amount = Console.ReadLine();
//try
//{
//    decimal amountValue = decimal.Parse(amount);
//} catch (FormatException) when (amount.Contains("$"))
//{
//    Console.WriteLine("В суммах нельзя использовать знак доллара!");
//} catch (FormatException)
//{
//    Console.WriteLine("Суммы должны содержать только цифры!");
//}
double Add(double a, double b)
{
    return a + b;
}
double a = 4.5;
double b = 2.5;
double answer = Add(a, b);
Console.WriteLine($"{a} + {b} = {answer}");