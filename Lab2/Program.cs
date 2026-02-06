using System;

class Cursor
{
    private int x;
    private int y;
    private string type;
    private int size;
    private bool visible;

    public Cursor(int x = 0, int y = 0, string type = "вертикальный", int size = 1)
    {
        this.x = Math.Max(0, x);
        this.y = Math.Max(0, y);
        this.type = (type == "горизонтальный" || type == "вертикальный") ? type : "вертикальный";
        this.size = Math.Max(1, Math.Min(15, size));
        this.visible = true;
        ShowStatus();
    }

    public void MoveTo(int newX, int newY)
    {
        x = Math.Max(0, newX);
        y = Math.Max(0, newY);
        if (visible) ShowStatus();
    }

    public void SetType(string newType)
    {
        type = (newType == "горизонтальный" || newType == "вертикальный") ? newType : type;
        if (visible) ShowStatus();
    }

    public void SetSize(int newSize)
    {
        size = Math.Max(1, Math.Min(15, newSize));
        if (visible) ShowStatus();
    }

    public void Hide()
    {
        Console.WriteLine("Курсор скрыт");
        visible = false;
    }

    public void Show()
    {
        visible = true;
        ShowStatus();
    }

    private void ShowStatus()
    {
        if (visible)
        {
            string symbol = type == "горизонтальный" ? "─".PadRight(size, '─') : "│".PadRight(size, '│');
            Console.WriteLine($"Курсор [{symbol}] в позиции ({x}, {y}), размер: {size}");
        }
    }

    public override string ToString()
    {
        return $"Cursor(x={x}, y={y}, type={type}, size={size}, visible={visible})";
    }
}

class Program
{
    public void Main()
    {
        Cursor cursor = new Cursor(5, 3, "горизонтальный", 5);

        Console.WriteLine("\n=== Демонстрация методов ===");

        cursor.MoveTo(10, 7);

        cursor.SetType("вертикальный");

        cursor.SetSize(10);

        cursor.Hide();

        cursor.MoveTo(15, 2);

        cursor.Show();

        Console.WriteLine("\n=== Интерактивный режим ===");
        Console.WriteLine("Введите команды (или 'exit' для выхода):");
        Console.WriteLine("move x y | type horizontal/vertical | size N | hide | show | status");

        while (true)
        {
            Console.Write("> ");
            string[] command = Console.ReadLine()!.Split(' ');

            if (command[0] == "exit") break;

            try
            {
                switch (command[0])
                {
                    case "move":
                        cursor.MoveTo(int.Parse(command[1]), int.Parse(command[2]));
                        break;
                    case "type":
                        cursor.SetType(command[1]);
                        break;
                    case "size":
                        cursor.SetSize(int.Parse(command[1]));
                        break;
                    case "hide":
                        cursor.Hide();
                        break;
                    case "show":
                        cursor.Show();
                        break;
                    case "status":
                        Console.WriteLine(cursor);
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда");
                        break;
                }
            }
            catch
            {
                Console.WriteLine("Ошибка ввода");
            }
        }
    }
}
