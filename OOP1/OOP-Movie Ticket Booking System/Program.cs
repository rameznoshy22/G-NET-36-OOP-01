using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Movie_Ticket_Booking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //MovieName
            Console.Write("Enter movie name: ");
            string movie = Console.ReadLine()!;

            //TicketType
            int typeInput;
            bool parsedInt;
            do
            {
             Console.Write("Enter ticket type (0=Standard/1=VIP/2=IMAX): ");
             parsedInt = int.TryParse(Console.ReadLine()!, out typeInput);
                
            }
            while (!parsedInt || (typeInput < 0 || typeInput > 2));
            TicketType type = (TicketType) typeInput;

            //Seat
            //Seat row
            bool parsedChar;
            char rowResult;
            do
            {
             Console.Write("Enter seat row (A-Z): ");
             parsedChar = char.TryParse(Console.ReadLine()!, out  rowResult);
            }
            while (!parsedChar || rowResult < 'A' || rowResult > 'Z');

     
            //Seat number 
            int SeatNumber;
            bool parsedInt1;
            do
            {
                Console.Write("Enter seat number: ");
                parsedInt1 = int.TryParse(Console.ReadLine()!, out SeatNumber);

            }
            while (!parsedInt1);

            //Price
            double price;
            bool parsedPrice;
            do
            {
             Console.Write("Enter ticket price: ");
             parsedPrice = double.TryParse(Console.ReadLine()!, out price);
                
            } while (!parsedPrice);

            //Discount
            double discount;
            bool parsedDiscount;
            do
            {
                Console.Write("Enter discount amount (0 if none): ");
                parsedDiscount = double.TryParse(Console.ReadLine()!, out discount);
            } while (!parsedDiscount);

            // Ticket
            Ticket ticket = new Ticket(movie, new Seat(rowResult, SeatNumber), type, price);
           
            // ticket info

            ticket.TicketInfo();

            // Apply discount
          
            ticket.BeforeDiscount(discount);
            ticket.ApplyDiscount(ref discount);
            ticket.AfterDiscount(discount);

        }

    }
}

