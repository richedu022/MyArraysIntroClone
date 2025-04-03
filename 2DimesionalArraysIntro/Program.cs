using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _2DimesionalArraysIntro
{
    class Program
    {
        static void Main(string[] args)
        {
            // Syntax: dataType[,] arrayName = new dataType[rows, columns];
            int[,] numbers = new int[3, 4]; // A 3-row, 4-column array

            //Initializing a 2D Array
            //A 2D array can be initialized in the declaration as shown in line 19:

            int[,] grid = {{1, 2, 3},{4, 5, 6},{7, 8, 9}};

            
            // Alternatively, if you prefer, present the elements in a grid/matrix format:

            int[,] gridAltFormat = 
                { 
                    { 1, 2, 3 }, 
                    { 4, 5, 6 }, 
                    { 7, 8, 9 } 
                };


            // Accessing Elements in a 2D Array
            // Elements are accessed using row and column indices:

            int value = grid[1, 2]; // Retrieves the value at row 1, column 2 (6)


            // Iterating Through a 2D Array

            // Using nested loops:

            for (int i = 0; i < grid.GetLength(0); i++) // Rows. GetLength(0) retrieves the
                                                        // number of rows in the grid array
            {
                for (int j = 0; j < grid.GetLength(1); j++) // Columns. GetLength(1) Retrieves
                                                            // the number of columns in the grid array
                {
                    Console.Write(grid[i, j] + " ");
                }
                Console.WriteLine();
            }

        }
    }
}
