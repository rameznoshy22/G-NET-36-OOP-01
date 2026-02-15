using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Movie_Ticket_Booking_System
{
    public struct Seat
    {
        public char Row { get; set; }
        public int Number { get; set; }
        public Seat(char row, int number)
        {
            Row = row;
            Number = number;
        }
    }
}
