Console.Write("Are you student (true/false): ");
bool.TryParse(Console.ReadLine(), out bool isStudent);

if (isStudent == true)
{
    Console.Write("Enter your name: ");
    string Name = Console.ReadLine();
    Console.Write("Enter your age: ");
    int.TryParse(Console.ReadLine(), out int age);
    Console.Write("Enter your heigh: ");
    double.TryParse(Console.ReadLine(), out double heigh);
    
    Console.WriteLine($"Student name: {Name} \nAge: {age}, \nHeigh: {heigh}");
}
else
{
    Console.WriteLine("Student not found");
}
