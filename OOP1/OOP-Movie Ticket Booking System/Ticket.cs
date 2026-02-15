using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Movie_Ticket_Booking_System
{
    public class Ticket
    {
        public string MovieName { get; set; }
        public TicketType Type { get; set; }
        public Seat Seat { get; set; }
        double Price { get; set; }
        public Ticket(string movieName, Seat seat, TicketType type, double price)
        {
            MovieName = movieName;
            Seat = seat;
            Type = type;
            Price = price;
        }
        public Ticket(string movieName) : this(movieName, new Seat('A', 1), TicketType.Standard, 50) { }

        public double CalcTotal(double taxPercent)
        {
            return Price + (Price * taxPercent / 100);
        }

        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0; // consumed
            }
        }

        public void TicketInfo()
        {
            Console.WriteLine("----- Ticket Info  -----");
            Console.WriteLine($"Movie    : {MovieName}");
            Console.WriteLine($"Type     : {Type}");
            Console.WriteLine($"Seat     : {Seat.Row}{Seat.Number}");
            Console.WriteLine($"Price    : {Price}");
            Console.WriteLine($"Total (14% tax) : {CalcTotal(14)}");
            Console.WriteLine("------------------------");
        }

        public void BeforeDiscount(double discountAmount)
        {
            Console.WriteLine("----- Before Discount  -----");
            Console.WriteLine($"Discount Before : {discountAmount}");
        }
        public void AfterDiscount(double discountAmount)
        {
            Console.WriteLine($"Discount After: {discountAmount}");
            Console.WriteLine($"Movie    : {MovieName}");
            Console.WriteLine($"Type     : {Type}");
            Console.WriteLine("------------------------");
        }
    }
}
