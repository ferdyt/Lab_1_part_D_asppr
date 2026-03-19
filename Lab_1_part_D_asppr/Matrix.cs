using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1_part_C_asppr
{
    internal class Matrix
    {
        private readonly double[,] _data;

        public int Rows { get; }
        public int Columns { get; }
        public int Rank { get; set; }
        public int SRowIndex { get; set; }

        public string[] RowHeaders { get; set; }
        public string[] ColumnHeaders { get; set; }
        public double GetMaxZ { get => this[this.Rows - 1, this.Columns - 1]; }

        public Matrix(double[,] matrix)
        {
            _data = matrix;
            Rows = matrix.GetLength(0);
            Columns = matrix.GetLength(1);
        }

        public double this[int row, int col]
        {
            get => _data[row, col];
            set => _data[row, col] = value;
        }

        public Matrix Clone()
        {
            int rows = Rows;
            int cols = Columns;
            double[,] newData = new double[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    newData[i, j] = this[i, j];

            Matrix newMatrix = new Matrix(newData);

            newMatrix.Rank = this.Rank;

            if (this.RowHeaders != null)
            {
                newMatrix.RowHeaders = (string[])this.RowHeaders.Clone();
            }

            if (this.ColumnHeaders != null)
            {
                newMatrix.ColumnHeaders = (string[])this.ColumnHeaders.Clone();
            }

            return newMatrix;
        }

        public void InitializeHeaders()
        {
            RowHeaders = new string[Rows];
            ColumnHeaders = new string[Columns];

            for (int i = 0; i < Rows - 1; i++)
            {
                RowHeaders[i] = "y" + (i + 1);
            }
            RowHeaders[Rows - 1] = "Z";

            for (int j = 0; j < Columns - 1; j++)
            {
                ColumnHeaders[j] = "x" + (j + 1);
            }
            ColumnHeaders[Columns - 1] = "1";
        }

        public void UpdateYHeaders()
        {
            int count = 1;

            for (int i = 0; i < Rows - 1; i++)
            {
                if (RowHeaders[i] == "0")
                {
                    continue;
                }

                RowHeaders[i] = "y" + count;
                count++;
            }
        }

        public Matrix AddSRow(double[] newRow)
        {
            int oldRows = this.Rows;
            int lastRowIndex = oldRows - 1;

            double[,] newData = new double[oldRows + 1, Columns];
            string[] newRowHeaders = new string[oldRows + 1];

            for (int i = 0; i < lastRowIndex; i++)
            {
                newRowHeaders[i] = this.RowHeaders[i];
                for (int j = 0; j < Columns; j++)
                {
                    newData[i, j] = this[i, j];
                }
            }

            int currentSRowNum = this.SRowIndex + 1;
            newRowHeaders[lastRowIndex] = "s" + currentSRowNum;
            for (int j = 0; j < Columns; j++)
            {
                newData[lastRowIndex, j] = newRow[j];
            }

            newRowHeaders[oldRows] = this.RowHeaders[lastRowIndex];
            for (int j = 0; j < Columns; j++)
            {
                newData[oldRows, j] = this[lastRowIndex, j];
            }

            Matrix newMatrix = new Matrix(newData)
            {
                Rank = this.Rank,
                SRowIndex = currentSRowNum,
                RowHeaders = newRowHeaders,
                ColumnHeaders = (string[])this.ColumnHeaders?.Clone()
            };

            return newMatrix;
        }

        public Matrix FilterColumn(int columnToExclude)
        {
            double[,] newData = new double[Rows, Columns - 1];
            string[] newColumnHeaders = new string[Columns - 1];

            for (int i = 0; i < Rows; i++)
            {
                int targetCol = 0;
                for (int j = 0; j < Columns; j++)
                {
                    if (j == columnToExclude) continue;

                    newData[i, targetCol] = _data[i, j];

                    if (i == 0 && ColumnHeaders != null)
                    {
                        newColumnHeaders[targetCol] = ColumnHeaders[j];
                    }
                    targetCol++;
                }
            }

            Matrix newMatrix = new Matrix(newData)
            {
                Rank = this.Rank,
                RowHeaders = (string[])this.RowHeaders?.Clone(),
                ColumnHeaders = newColumnHeaders
            };

            return newMatrix;
        }
    }
}