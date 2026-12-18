int attendance = 78;
// if (attendance >= 75)
// {
//     Console.WriteLine("Eligible for exam!");
// } else
// {
//     Console.WriteLine("Short Attendance");
// }

//Ternary shorthand
string status = (attendance >= 75) ? "Passed" : "Detained";

Console.WriteLine("You're " + status);