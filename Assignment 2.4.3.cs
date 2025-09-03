/* Assignment 2.4.3
3. Write a C# Sharp program to accept a coordinate point in an XY coordinate system and determine in which quadrant the coordinate point lies.
    Test Data :
    Input the value for X coordinate :7
    Input the value for Y coordinate :9
    Expected Output :
    The coordinate point (7,9) lies in the First quadrant.
*/
namespace Assignment_2._4._3
{
    public class Program
    {
        /// <summary> Prompts the user for input and ensures a non-empty string is returned.</summary>
        /// <param name="prompt">The message to display to the user.</param>
        /// <returns>A non-null, non-whitespace string from the user.</returns>
        private static string GetRequiredString(string prompt)
        {
            string? input;
            do
            {
                Console.Write(prompt);
                input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Input cannot be empty. Please try again.");
                }
            } while (string.IsNullOrWhiteSpace(input));
            return input;
        }

        /// <summary> Prompts the user for input, validates it, and converts it to the specified type `T`.
        /// See https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/generics for more details.
        /// </summary>
        /// <typeparam name="T">The desired type (e.g., int, decimal, double), which must be parsable.</typeparam>
        /// <param name="prompt">The message to display to the user.</param>
        /// <param name="parseErrorMessage">An optional custom error message to display on parsing failure.</param>
        /// <returns>A valid value of type `T` from the user.</returns>
        private static T GetUserInput<T>(string prompt, string? parseErrorMessage = null) where T : IParsable<T>
        {
            T? value;

            while (!T.TryParse(GetRequiredString(prompt), null, out value))// Calls GetUserInput() to get the raw user input first.
            {
                Console.WriteLine(parseErrorMessage ?? $"Invalid input. Please enter a valid {typeof(T).Name}.");
            }
            return value;
        }

        public static void Main(string[] args)
        {
            Coordinate coordinate = new Coordinate
            {
                X = GetUserInput<double>("Input the value for X coordinate: "),
                Y = GetUserInput<double>("Input the value for Y coordinate: ")
            };

            Console.WriteLine($"The coordinate point ({coordinate.X},{coordinate.Y}) lies {coordinate.Quadrant} .");
        }
    }
}