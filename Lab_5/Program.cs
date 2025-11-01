using System;

public class MyMatrix//creating class
{

    private int[,] matrix;//class fields
    private int rows;
    private int columns;
    private static Random random = new Random();
    private static int minValue;
    private static int maxValue;

   
    public MyMatrix(int rows, int columns)//constructor
    {
        if (rows <= 0 || columns <= 0)
            throw new ArgumentException("Число строк и столбцов должно быть положительным");

        this.rows = rows;
        this.columns = columns;
        matrix = new int[rows, columns];

        
        GetRangeFromUser();//requesting a range from the user
        Fill();
    }

   
    private static void GetRangeFromUser()//method of request a range from the user
    {
        Console.Write("Введите минимальное значение для заполнения матрицы: ");
        minValue = int.Parse(Console.ReadLine());

        Console.Write("Введите максимальное значение для заполнения матрицы: ");
        maxValue = int.Parse(Console.ReadLine());

        if (minValue > maxValue)
            throw new ArgumentException("Минимальное значение не может быть больше максимального");
    }

    
    public void Fill()//the method of filling the matrix with random numbers
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                matrix[i, j] = random.Next(minValue, maxValue + 1);
            }
        }
    }

    
    public void ChangeSize(int newRows, int newColumns)//method of changing size
    {
        if (newRows <= 0 || newColumns <= 0)
            throw new ArgumentException("Новый размер должен быть положительным");

        int[,] newMatrix = new int[newRows, newColumns];

        
        for (int i = 0; i < Math.Min(rows, newRows); i++)//copying existing values
        {
            for (int j = 0; j < Math.Min(columns, newColumns); j++)
            {
                newMatrix[i, j] = matrix[i, j];
            }
        }

        
        for (int i = 0; i < newRows; i++)//filling new cells with random numbers
        {
            for (int j = 0; j < newColumns; j++)
            {
                if (i >= rows || j >= columns)
                {
                    newMatrix[i, j] = random.Next(minValue, maxValue + 1);
                }
            }
        }

        matrix = newMatrix;
        rows = newRows;
        columns = newColumns;
    }

    public void ShowPartially(int startRow, int endRow, int startColumn, int endColumn)//method for outputting a part of the matrix
    {
        if (startRow < 0 || endRow >= rows || startColumn < 0 || endColumn >= columns ||
            startRow > endRow || startColumn > endColumn)
            throw new ArgumentException("Некорректные границы для вывода");

        Console.WriteLine($"Часть матрицы (строки {startRow}-{endRow}, столбцы {startColumn}-{endColumn}):");

        for (int i = startRow; i <= endRow; i++)
        {
            for (int j = startColumn; j <= endColumn; j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    
    public void Show()//method for outputting the entire matrix
    {
        Console.WriteLine("Полная матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    
    public int this[int index1, int index2]//indexator
    {
        get
        {
            if (index1 < 0 || index1 >= rows || index2 < 0 || index2 >= columns)
                throw new IndexOutOfRangeException("Индекс вне границ матрицы");
            return matrix[index1, index2];
        }
        set
        {
            if (index1 < 0 || index1 >= rows || index2 < 0 || index2 >= columns)
                throw new IndexOutOfRangeException("Индекс вне границ матрицы");
            matrix[index1, index2] = value;
        }
    }

    
    public int Rows => rows;//properties for obtaining matrix sizes
    public int Columns => columns;
}


class Program//main programm
{
    static void Main(string[] args)
    {
        try
        {

            Console.WriteLine("Создание матрицы 3x4:");//creating a 3x4 matrix
            MyMatrix matrix = new MyMatrix(3, 4);
            matrix.Show();

            
            Console.WriteLine("Элемент [1,2]: " + matrix[1, 2]);//indexator demonstration
            matrix[1, 2] = 101;
            Console.WriteLine("После изменения элемента [1,2] = 101:");
            matrix.Show();

            matrix.ShowPartially(0, 1, 1, 3);//output of a part of the matrix

           
            Console.WriteLine("Изменение размера на 4x5:");//changing the size of the matrix (increasing)
            matrix.ChangeSize(4, 5);
            matrix.Show();
            Console.WriteLine("Изменение размера на 2x3:");//changing the size of the matrix (reducing)
            matrix.ChangeSize(2, 3);
            matrix.Show();

            Console.WriteLine("Перезаполнение матрицы:");//Refilling the matrix
            matrix.Fill();
            matrix.Show();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}