using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBooker {
    internal class Movies {

        // Set the constants, tax rate, student discount and currency
        const double TAX_RATE = 0.06;
        const double STUDENT_DISCOUNT = 0.15;
        const string CURRENCY = "SEK";

        // Set the movie titles, times and base prices
        public static string[] movieTitles = { "Inception", "The Matrix", "Interstellar", "The Dark Knight" };
        public static string[] movieTimes = { "10:00", "14:00", "18:00", "22:00" };
        public static double[] basePrices = { 120.0, 140.0, 150.0, 130.0 };

        // Set the selected movie index, time, ticket count, and student discount boolean
        public static int selectedMovieIndex = -1;
        public static string selectedTime = "";
        public static int ticketCount = 0;
        public static bool isStudent = false;

        // Calculate the total price
        static double CalculatePrice( int tickets, double basePrice ) => tickets * basePrice;

        // Calculate the total price with student discount
        static double CalculatePrice( int tickets, double basePrice, double discountPrecent ) => tickets * basePrice * ( 1 - discountPrecent );

        // List the movies
        public static void ListMovies( string[] movieTitles, string[] movieTimes, double[] basePrices ) {
            Console.WriteLine( "\n-------------- MOVIES --------------" );

            for ( int i = 0; i < movieTitles.Length; i++ ) {

                // Print the movie with its index + 1, to not have a 0 index
                Console.WriteLine( $"{i + 1}. {movieTitles[i]} ({movieTimes[i]}) - {basePrices[i]} {CURRENCY}" );
            }

            Console.WriteLine( "------------------------------------\n" );
        }

        // Select the movie and the amount of tickets
        public static void BuyMovieTickets(
            string[] movies,
            string[] times,
            double[] basePrices,
            ref int selectedMovieIndex,
            ref string selectedTime,
            ref int ticketCount
        ) {
            Console.WriteLine( "\n----------- SELECT MOVIE -----------" );

            // List the movies
            ListMovies( movies, times, basePrices );

            // Get entered movie number choice
            Console.Write( "Enter movie number: " );

            string movieInput = Console.ReadLine();

            // This variable will hold the movie choice, so it can be used outside the loop
            int movieChoice;

            while ( !int.TryParse( movieInput, out movieChoice ) || movieChoice < 1 || movieChoice > movies.Length ) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write( "\nInvalid choice.\n\n" );
                Console.ResetColor();
                Console.Write( "Enter a valid movie number: " );
                movieInput = Console.ReadLine();
            }

            // Set the selected movie index to be -1 of the choice, to get the correct index
            selectedMovieIndex = movieChoice - 1;

            // Ask for the showtime
            Console.Write( "Enter show time (e.g 18:00): " );
            string inputTime = Console.ReadLine();

            while( Array.IndexOf( times, inputTime) == -1 || movieTimes[ selectedMovieIndex ] != inputTime ) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine( "\nInvalid showtime.\n" );
                Console.ResetColor();
                Console.Write( "Enter a valid showtime: " );
                inputTime = Console.ReadLine();
            }

            selectedTime = inputTime;

            // Ask for the amount of tickets
            Console.Write( "Enter number of tickets: " );

            string ticketsInput = Console.ReadLine();
            int tickets;

            while( !int.TryParse( ticketsInput, out tickets ) || tickets <= 0 ) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine( "\nInvalid number of tickets.\n" );
                Console.ResetColor();
                Console.Write( "Enter a valid number of tickets: " );
                ticketsInput = Console.ReadLine();
            }

            // Set the ticket count
            ticketCount = tickets;

            // Print a message saying the movie tickets has been purchased
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine( $"\nYou purchased {movies[selectedMovieIndex]} at {selectedTime} with {ticketCount} tickets.\n" );
            Console.ResetColor();
        }

        // Toggle the student discount
        public static void ToggleStudentDiscount( ref bool isStudent ) {
            isStudent = !isStudent;

            Console.ForegroundColor = isStudent ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine( isStudent ? $"\nStudent discount applied.\n" : $"\nStudent discount removed.\n" );
            Console.ResetColor();
        }

        // Print the receipt
        public static void PrintReceipt(
            string[] movieTitles,
            string[] movieTimes,
            double[] basePrices,
            int selectedMovieIndex,
            string selectedTime,
            int ticketCount,
            bool isStudent
        ) {

            // If the user has not selected a movie or ticket count
            if ( selectedMovieIndex == -1 || ticketCount <= 0 ) {
                Console.WriteLine( "\nNo valid booking found! Please select a movie and tickets first.\n" );
                return;
            }

            // Get the base price for the selected movie
            double basePrice = basePrices[ selectedMovieIndex ];

            // Calculate the total with or without student discount
            double total = isStudent
                ? CalculatePrice( ticketCount, basePrice, STUDENT_DISCOUNT )
                : CalculatePrice( ticketCount, basePrice );

            // Apply the tax to the total
            double tax = total * TAX_RATE;

            // Get the final total price (total + tax)
            double finalTotal = total + tax;

            // Print the receipt
            Console.WriteLine( "\n--- RECEIPT ---" );
            Console.WriteLine( $"Movie: {movieTitles[selectedMovieIndex]}" );
            Console.WriteLine( $"Showtime: {movieTimes[selectedMovieIndex]}" );
            Console.WriteLine( $"Tickets: {ticketCount}" );
            Console.WriteLine( $"Total: {total:F2} {CURRENCY}" );
            Console.WriteLine( $"Tax: {tax:F2} {CURRENCY}" );
            Console.WriteLine( $"Total: {finalTotal:F2} {CURRENCY}" );
            Console.WriteLine( "---------------\n" );
        }
    }
}
