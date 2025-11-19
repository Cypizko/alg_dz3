using System;
using System.Collections.Generic;
using System.Text;

public class Double_List_Node<T>
{
    public T Data { get; set; }
    public Double_List_Node<T> Next { get; set; }
    public Double_List_Node<T> Prior { get; set; }

    public Double_List_Node(T data)
    {
        Data = data;
        Next = null;
        Prior = null;
    }
}

public class MyQueue<T>
{
    private Double_List_Node<T> Begin;
    private Double_List_Node<T> End;

    public MyQueue()
    {
        Begin = null;
        End = null;
    }

    public bool Empty_Queue()
    {
        return Begin == null;
    }

    public void Add_Item_Queue(T NewElem)
    {
        Double_List_Node<T> newNode = new Double_List_Node<T>(NewElem);
        if (Empty_Queue())
        {
            Begin = newNode;
            End = newNode;
        }
        else
        {
            End.Next = newNode;
            newNode.Prior = End;
            End = newNode;
        }
    }

    public T Extract_Item_Queue()
    {
        if (Empty_Queue())
        {
            throw new InvalidOperationException("Черга порожня.");
        }

        T data = Begin.Data;
        Begin = Begin.Next;

        if (Begin != null)
        {
            Begin.Prior = null;
        }
        else
        {
            End = null;
        }
        return data;
    }

    private void Print_Double_List(Double_List_Node<T> node)
    {
        if (node != null)
        {
            Console.Write(node.Data);
            if (node.Next != null)
            {
                Console.Write(" -> ");
            }
            Print_Double_List(node.Next);
        }
    }

    public void Print_Queue()
    {
        if (Empty_Queue())
        {
            Console.WriteLine("Черга порожня.");
            return;
        }
        Console.Write("Begin -> ");
        Print_Double_List(Begin);
        Console.WriteLine(); 
    }

    private void Delete_Double_List(Double_List_Node<T> node)
    {
        if (node != null)
        {
            Delete_Double_List(node.Next);
            node = null;
        }
    }

    public void Clear_Queue()
    {
        Delete_Double_List(Begin);
        Begin = null;
        End = null;
    }
}


public class Single_List_Node<T>
{
    public T Data { get; set; }
    public Single_List_Node<T> Next { get; set; }

    public Single_List_Node(T data)
    {
        Data = data;
        Next = null;
    }
}

public class MyStack<T>
{
    private Single_List_Node<T> Top;

    public MyStack()
    {
        Top = null;
    }

    public bool Empty_Stack()
    {
        return Top == null;
    }

    public void Push_Stack(T NewElem)
    {
        Single_List_Node<T> newNode = new Single_List_Node<T>(NewElem);
        newNode.Next = Top;
        Top = newNode;
    }

    public T Pop_Stack()
    {
        if (Empty_Stack())
        {
            throw new InvalidOperationException("Стек порожній.");
        }

        T data = Top.Data;
        Top = Top.Next;
        return data;
    }

    public T Peek_Stack()
    {
        if (Empty_Stack())
        {
            throw new InvalidOperationException("Стек порожній.");
        }
        return Top.Data;
    }

    private void Print_Single_List(Single_List_Node<T> node)
    {
        if (node != null)
        {
            Console.Write(node.Data);
            if (node.Next != null)
            {
                Console.Write(" -> ");
            }
            Print_Single_List(node.Next);
        }
    }

    public void Print_Stack()
    {
        if (Empty_Stack())
        {
            Console.WriteLine("Стек порожній.");
            return;
        }
        Console.Write("Top -> ");
        Print_Single_List(Top);
        Console.WriteLine(); 
    }

    private void Delete_Single_List(Single_List_Node<T> node)
    {
        if (node != null)
        {
            Delete_Single_List(node.Next);
            node = null;
        }
    }

    public void Clear_Stack()
    {
        Delete_Single_List(Top);
        Top = null;
    }
}


public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("\n--- ГОЛОВНЕ МЕНЮ ---");
            Console.WriteLine("Оберіть завдання:");
            Console.WriteLine("1. Завдання 1 (Черга: парні, потім непарні числа)");
            Console.WriteLine("2. Завдання 2 (Стек: дублювання символу 'Ch')");
            Console.WriteLine("3. Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();
            Console.Clear(); 

            switch (choice)
            {
                case "1":
                    Run_Task_1();
                    break;
                case "2":
                    Run_Task_2();
                    break;
                case "3":
                    Console.WriteLine("Завершення роботи...");
                    return;
                default:
                    Console.WriteLine("Невірний вибір");
                    break;
            }
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
            Console.Clear();
        }
    }

    public static void Run_Task_1()
    {
        Console.WriteLine("--- ЗАВДАННЯ 1 ---");
        Console.WriteLine("Завдання: Перебудувати чергу (Парні -> Непарні)");

        MyQueue<int> queue = Make_Queue_From_Input();

        Console.WriteLine("\nПочаткова черга:");
        queue.Print_Queue();

        Rearrange_Queue(queue);

        Console.WriteLine("\nЧерга після перебудови:");
        queue.Print_Queue();

        queue.Clear_Queue();
    }

    public static void Rearrange_Queue(MyQueue<int> queue)
    {
        MyQueue<int> evenQueue = new MyQueue<int>();
        MyQueue<int> oddQueue = new MyQueue<int>();

        while (!queue.Empty_Queue())
        {
            int item = queue.Extract_Item_Queue();
            if (item % 2 == 0)
            {
                evenQueue.Add_Item_Queue(item);
            }
            else
            {
                oddQueue.Add_Item_Queue(item);
            }
        }

        while (!evenQueue.Empty_Queue())
        {
            queue.Add_Item_Queue(evenQueue.Extract_Item_Queue());
        }

        while (!oddQueue.Empty_Queue())
        {
            queue.Add_Item_Queue(oddQueue.Extract_Item_Queue());
        }
    }
    public static MyQueue<int> Make_Queue_From_Input()
    {
        MyQueue<int> queue = new MyQueue<int>();
        Console.WriteLine("Введіть числа:");

        string input = Console.ReadLine();
        string[] numbersAsStrings = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (string numString in numbersAsStrings)
        {
            if (int.TryParse(numString, out int number))
            {
                queue.Add_Item_Queue(number);
            }
            else
            {
                Console.WriteLine($"Помилка: '{numString}' не є коректним числом.");
            }
        }
        return queue;
    }

    public static void Run_Task_2()
    {
        Console.WriteLine("--- ЗАВДАННЯ 2 ---");
        Console.WriteLine("Завдання: Перетворити послідовність, що дублює символ '+'");

        const char SpecialChar = '+';

        Console.WriteLine("Введіть послідовність латинських букв, що закінчується крапкою:");
        string input = Console.ReadLine();

        MyStack<char> stack = new MyStack<char>();

        Process_Sequence_To_Stack(stack, input, SpecialChar);

        Console.WriteLine("\nСтан стека після обробки (Top -> ...):");
        stack.Print_Stack();

        StringBuilder result = new StringBuilder();
        while (!stack.Empty_Stack())
        {
            result.Append(stack.Pop_Stack());
        }

        char[] charArray = result.ToString().ToCharArray();
        Array.Reverse(charArray);

        Console.WriteLine($"\nРезультат: {new string(charArray)}");

        stack.Clear_Stack();
    }

    public static void Process_Sequence_To_Stack(MyStack<char> stack, string input, char specialChar)
    {
        foreach (char c in input)
        {
            if (c == '.')
            {
                break;
            }

            if (c == specialChar)
            {
                if (!stack.Empty_Stack())
                {
                    char previousChar = stack.Peek_Stack();
                    stack.Push_Stack(previousChar);
                }
            }
            else
            {
                stack.Push_Stack(c);
            }
        }
    }
}