namespace LR442;

internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите количество строк: ");
        int n;

        while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.WriteLine("Неверный ввод. Введите положительное целое число.");
            Console.Write("Введите количество строк: ");
        }

        StringProcessor[] arr = new StringProcessor[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите строку {i + 1}: ");
            string line = Console.ReadLine() ?? "";
            arr[i] = new StringProcessor(line);
        }

        Console.WriteLine("\nРезультат обработки:\n");

        for (int i = 0; i < n; i++)
        {
            arr[i].Print();
        }
    }
}