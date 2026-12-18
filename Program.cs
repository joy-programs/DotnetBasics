// int attendance = 78;
// if (attendance >= 75)
// {
//     Console.WriteLine("Eligible for exam!");
// } else
// {
//     Console.WriteLine("Short Attendance");
// }

//Ternary shorthand
// string status = (attendance >= 75) ? "Passed" : "Detained";
// Console.WriteLine("You're " + status);

// //String Interpolation = programming feature that lets you embed variables,
// //expressions calls direcltly inside a string literal.
// // done using $"<string>"
// var name = "JK";
// Console.WriteLine($"Hello {name}");

// for (int i = 1; i <= 3; i++)
// {
//     Console.WriteLine($"Attempt {i}");
// }


// var battery = 10;
// while (battery > 0)
// {
//     Console.WriteLine($"Your battery percentage is {battery}%");
//     battery--;
// }



// string[] squads = {"Quantum Compilers", "Stark Stack", "Binary Marvels", "Vibranium Core"};
// foreach (var squad in squads)
// {
//     Console.WriteLine(squad);
// }


Console.Write("Enter your name: ");
string? name = Console.ReadLine();
//string? means that "name" can have a null value if no input is provided.

Console.Write("Enter your birth year: ");
int.TryParse(Console.ReadLine(), out int birthYear);
//TryParse converts the input "BirthYear" into an integer. If the input is an invalid one, it sets birthYear to 0.

//String Interpolation ($"")
Console.WriteLine($"Hi {name}, you are roughly {2026 - birthYear} years old.");