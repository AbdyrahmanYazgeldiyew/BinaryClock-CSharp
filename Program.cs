using System;
using System.Threading;

namespace BinaryClockApp
{
    class Program
    {
        // Configuration: Colors and UI characters
        // Defined at the top level for easy customization/theming later on.
        private static readonly ConsoleColor ColorOn = ConsoleColor.Magenta;
        private static readonly ConsoleColor ColorOff = ConsoleColor.DarkGray;
        private static readonly ConsoleColor ColorText = ConsoleColor.Cyan;

        // Using circle characters for a more polished "LED" look
        private static readonly char LedOn = '#';
        private static readonly char LedOff = '0';

        static void Main(string[] args)
        {
            SetupConsole();

            Console.WriteLine("Starting Binary Clock... (Press any key to exit)");
            Thread.Sleep(1000); // Small delay for user experience

            // Main Program Loop
            // We use KeyAvailable checks instead of 'while(true)' to allow a graceful exit.
            while (!Console.KeyAvailable)
            {
                DrawClock();

                // Update every second to reduce CPU usage
                Thread.Sleep(1000);
            }

            // Clean exit
            Console.ResetColor();
            Console.Clear();
            Console.WriteLine("Goodbye!");
        }

        private static void SetupConsole()
        {
            Console.CursorVisible = false;
            Console.Title = "Pro Binary Clock";
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();
        }

        private static void DrawClock()
        {
            DateTime now = DateTime.Now;

            // Reset cursor to (0,0) instead of Clear() to prevent screen flickering
            Console.SetCursorPosition(0, 0);

            // Print Header
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n    H H   M M   S S  ");
            Console.WriteLine("   ----------------- ");

            // Get digits for Hours, Minutes, and Seconds
            // Array structure: [H1, H2, M1, M2, S1, S2]
            int[] timeDigits = GetTimeDigits(now);

            // STEP 1: RENDER THE BINARY LED GRID
            // We loop from the top row (Value 8) down to the bottom row (Value 1)
            for (int row = 3; row >= 0; row--)
            {
                int bitValue = (int)Math.Pow(2, row); // Calculates 8, 4, 2, 1
                Console.Write("   "); // Left margin

                for (int col = 0; col < 6; col++)
                {
                    int currentDigit = timeDigits[col];

                    // Bitwise operation to check if the LED should be ON
                    bool isLedActive = (currentDigit & bitValue) != 0;

                    RenderLed(isLedActive);

                    // Add spacing between Hour, Minute, and Second groups
                    if (col == 1 || col == 3) Console.Write("   ");
                }
                Console.WriteLine(); // Move to next row
            }

            Console.WriteLine("   ----------------- ");

            // STEP 2: RENDER THE HUMAN READABLE NUMBERS
            RenderDigitalTime(timeDigits);
        }

        // Helper method to split time into individual digits
        private static int[] GetTimeDigits(DateTime time)
        {
            return new int[]
            {
                time.Hour / 10,   time.Hour % 10,
                time.Minute / 10, time.Minute % 10,
                time.Second / 10, time.Second % 10
            };
        }

        // Helper method to draw a single LED
        private static void RenderLed(bool isActive)
        {
            if (isActive)
            {
                Console.ForegroundColor = ColorOn;
                Console.Write($" {LedOn} ");
            }
            else
            {
                Console.ForegroundColor = ColorOff;
                Console.Write($" {LedOff} ");
            }
        }

        // Helper method to draw the digital numbers at the bottom
        private static void RenderDigitalTime(int[] digits)
        {
            Console.Write("   "); // Left alignment
            for (int i = 0; i < 6; i++)
            {
                Console.ForegroundColor = ColorText;
                Console.Write($" {digits[i]} ");

                // Add colon separators (:) between groups
                if (i == 1 || i == 3)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write(" : ");
                }
            }
            Console.WriteLine("\n");
        }
    }
}