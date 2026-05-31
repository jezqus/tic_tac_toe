using System;
using System.Collections.Generic;
using System.Text;

namespace TicTacToe
{
    public class Board
    {
        public int[,] Table;

        public Board() 
        {
            this.Table = new int[3, 3]; 
        }


    }
}
