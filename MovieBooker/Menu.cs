using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBooker {
    internal class Menu {
        static Dictionary<int, MenuItem> MenuItems = new() {
            { 1, new MenuItem( "List Movies", () => Movies.ListMovies( Movies.movieTitles, Movies.movieTimes, Movies.basePrices ) ) },
            { 2, new MenuItem( "Select Movie", () => Movies.SelectMovieAndTickets(
                Movies.movieTitles,
                Movies.movieTimes,
                Movies.basePrices,
                ref Movies.selectedMovieIndex,
                ref Movies.selectedTime,
                ref Movies.ticketCount
            ) ) },
            { 3, new MenuItem( "Toggle Student Discount", () => Movies.ToggleStudentDiscount( ref Movies.isStudent ) ) },
            { 4, new MenuItem( "Print Receipt", () => Movies.PrintReceipt(
                movieTitles: Movies.movieTitles,
                movieTimes: Movies.movieTimes,
                basePrices: Movies.basePrices,
                selectedMovieIndex: Movies.selectedMovieIndex,
                selectedTime: Movies.selectedTime,
                ticketCount: Movies.ticketCount,
                isStudent: Movies.isStudent
            ) ) },
            { 5, new MenuItem( "Exit", () => { Environment.Exit( 0 ); } ) }
        };

        public static void ShowMenu() {
            while ( true ) {
                foreach ( var item in MenuItems ) {
                    Console.WriteLine( $"{item.Key}. {item.Value.Name}" );
                }

                Console.Write( "> " );
                var input = Console.ReadLine();

                if ( int.TryParse( input, out var choice ) && MenuItems.ContainsKey( choice ) ) {
                    MenuItems[choice].Action();
                } else {
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine( "Invalid choice" );
                    Console.ResetColor();
                    Console.WriteLine();
                }
            }
        }
    }

    internal class MenuItem {
        public string Name { get; }
        public Action Action { get; }
        public MenuItem( string name, Action action ) {
            Name = name;
            Action = action;
        }
    }
}
