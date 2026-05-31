using System;
using System.Collections.Generic;
using System.Text;

namespace TicTacToe
{
    public static class LinesHelper
    {
        public static List<List<(int x, int y)>> BoardLines = new List<List<(int x, int y)>>()
        {
            new List<(int x, int y)>() { (0,0), (1,1), (2,2) },
            new List<(int x, int y)>() { (2,0), (1,1), (0,2) },

            new List<(int x, int y)>() { (0,0), (0,1), (0,2) },
            new List<(int x, int y)>() { (1,0), (1,1), (1,2) },
            new List<(int x, int y)>() { (2,0), (2,1), (2,2) },

            new List<(int x, int y)>() { (0,0), (1,0), (2,0) },
            new List<(int x, int y)>() { (0,1), (1,1), (2,1) },
            new List<(int x, int y)>() { (0,2), (1,2), (2,2) },
        };
    }
}
