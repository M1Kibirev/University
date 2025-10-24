using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MathNet.Numerics.LinearAlgebra;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace lab4
{
    internal static class Utilities
    {
        public static int[,] GetSubsequence(string text, string alphabet, int step)
        {
            var temp = text;

            // Дополняем строку пробелами
            for (var i = 0; i < step - text.Length % step; i++)
                temp += "_";

            var matrix = Matrix<double>.Build.Dense(temp.Length / step, step);

            // Разбиваем текст на последовательности
            for (var i = 0; i < matrix.RowCount; i++)
            {
                for (var j = 0; j < matrix.ColumnCount; j++)
                {
                    matrix[i, j] = alphabet.IndexOf(temp[i * step + j]);
                }
            }

            return ConvertMatrixToIntArray(matrix);
        }

        static int[,] ConvertMatrixToIntArray(Matrix<double> matrix)
        {
            int rows = matrix.RowCount;
            int cols = matrix.ColumnCount;

            int[,] array = new int[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    array[i, j] = (int)Math.Round(matrix[i, j]);

            return array;
        }

        public static int[,] GenerateMatrix(int size, int modulus)
        {
            var random = new Random();
            var matrix = Matrix<double>.Build.Dense(size, size);

            while (true)
            {
                matrix = Matrix<double>.Build.Dense(size, size, (i, j) => random.Next(0, modulus - 1));
                if (matrix.Determinant() == 1 && IsIdentity(ConvertMatrixToIntArray(matrix), GetInverseMatrix(ConvertMatrixToIntArray(matrix), modulus), modulus))
                    break;
            }

            return ConvertMatrixToIntArray(matrix);
        }

        public static int[,] GetInverseMatrix(int[,] matrix, int modulus)
        {
            var rows = matrix.GetLength(0);
            var cols = matrix.GetLength(1);

            var doubleArray = new double[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    doubleArray[i, j] = (double)matrix[i, j];

            var invertMatrix = Matrix<double>.Build.DenseOfArray(doubleArray).Inverse();

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    invertMatrix[i, j] = invertMatrix[i, j] % modulus;

            //Debug.WriteLine(invertMatrix.ToString());

            return ConvertMatrixToIntArray(invertMatrix);
        }

        public static bool IsIdentity(int[,] matrix1, int[,] matrix2, int modulus)
        {
            var rows1 = matrix1.GetLength(0);
            var cols1 = matrix1.GetLength(1);

            var doubleArray1 = new double[rows1, cols1];

            for (int i = 0; i < rows1; i++)
                for (int j = 0; j < cols1; j++)
                    doubleArray1[i, j] = (double)matrix1[i, j];

            var rows2 = matrix2.GetLength(0);
            var cols2 = matrix2.GetLength(1);

            var doubleArray2 = new double[rows2, cols2];

            for (int i = 0; i < rows2; i++)
                for (int j = 0; j < cols2; j++)
                    doubleArray2[i, j] = (double)matrix2[i, j];

            var m1 = Matrix<double>.Build.DenseOfArray(doubleArray1);
            var m2 = Matrix<double>.Build.DenseOfArray(doubleArray2);

            //Debug.WriteLine(m1 * m2);

            var result = m1 * m2;

            for (int i = 0; i < rows1; i++)
                for (int j = 0; j < cols1; j++)
                {
                    result[i, j] = result[i, j] % modulus;
                    if (Math.Abs(result[i, j]) < 0.000000000001)
                    {
                        result[i, j] = 0;
                    }
                }

            var unitMatrix = Matrix<double>.Build.DenseIdentity(result.ColumnCount);

            var intmatrix1 = ConvertMatrixToIntArray(result);
            var intmatrix2 = ConvertMatrixToIntArray(unitMatrix);

            for (int i = 0; i < intmatrix1.GetLength(0); i++)
            {
                for (int j = 0; j < intmatrix1.GetLength(1); j++)
                {
                    if (intmatrix1[i, j] != intmatrix2[i, j])
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public static int[] GenerateRandomVector(int size)
        {
            var rand = new Random();
            var vector = new int[size];

            for (int i = 0; i < size; i++)
            {
                vector[i] = rand.Next(0, 10);
            }

            return vector;
        }

        public static string MatrixToString<T>(T[,] matrix)
        {
            var sb = new StringBuilder();

            sb.AppendLine();
            for (var i = 0; i < matrix.GetLength(0); i++)
            {
                for(var j = 0; j < matrix.GetLength(1); j++)
                {
                    sb.Append(matrix[i, j]);
                    if (j < matrix.GetLength(1) - 1)
                        sb.Append(", ");
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        public static int[,] NormalizeMatrix(int[,] matrix, int modulus)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = ((matrix[i, j] % modulus) + modulus) % modulus;
                }
            }

            return matrix;
        }

        public static string VectorToString(int[] vector)
        {
            var sb = new StringBuilder();

            for (int i = 0; i < vector.Length; i++)
            {
                sb.Append(vector[i]);
                if (i < vector.Length - 1)
                {
                    sb.Append(", ");
                }
            }

            return sb.ToString();
        }
    }
}
