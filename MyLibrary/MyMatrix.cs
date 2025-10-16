using System;
using System.Text;

namespace MyLibrary
{
    public class MyMatrix
    {
        public int Rows { get; }
        public int Cols { get; }
        private readonly double[,] data;

        public MyMatrix(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0) throw new ArgumentException("Invalid dimensions.");
            Rows = rows; Cols = cols; data = new double[rows, cols];
        }

        public MyMatrix(double[,] initial)
        {
            Rows = initial.GetLength(0);
            Cols = initial.GetLength(1);
            data = (double[,])initial.Clone();
        }

        public void FillRandom(int min, int max, Random? rnd = null)
        {
            rnd ??= new Random();
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    data[i, j] = rnd.Next(min, max + 1);
        }

        public double this[int r, int c]
        {
            get => data[r, c];
            set => data[r, c] = value;
        }

        public static MyMatrix operator +(MyMatrix a, MyMatrix b)
        {
            if (a.Rows != b.Rows || a.Cols != b.Cols) throw new ArgumentException("Size mismatch.");
            var res = new MyMatrix(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < a.Cols; j++)
                    res[i, j] = a[i, j] + b[i, j];
            return res;
        }

        public static MyMatrix operator -(MyMatrix a, MyMatrix b)
        {
            if (a.Rows != b.Rows || a.Cols != b.Cols) throw new ArgumentException("Size mismatch.");
            var res = new MyMatrix(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < a.Cols; j++)
                    res[i, j] = a[i, j] - b[i, j];
            return res;
        }

        public static MyMatrix operator *(MyMatrix a, MyMatrix b)
        {
            if (a.Cols != b.Rows) throw new ArgumentException("Incompatible for multiplication.");
            var res = new MyMatrix(a.Rows, b.Cols);
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < b.Cols; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < a.Cols; k++)
                        sum += a[i, k] * b[k, j];
                    res[i, j] = sum;
                }
            return res;
        }

        public static MyMatrix operator *(MyMatrix a, double s)
        {
            var res = new MyMatrix(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < a.Cols; j++)
                    res[i, j] = a[i, j] * s;
            return res;
        }

        public static MyMatrix operator /(MyMatrix a, double s)
        {
            if (s == 0) throw new DivideByZeroException();
            var res = new MyMatrix(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < a.Cols; j++)
                    res[i, j] = a[i, j] / s;
            return res;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                    sb.Append($"{data[i, j],8:F2}");
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
