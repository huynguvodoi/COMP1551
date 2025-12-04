using System;
using System.Collections.Generic;
using System.Linq;


// 1. BASE CLASS (PERSON) - Demonstrates Abstraction and Encapsulation

/// <summary>
/// The base class for all users in the system (Teacher, Admin, Student).
/// Contains common properties and a virtual method for polymorphic display.
/// </summary>
public class Person
{
    // Encapsulation is achieved by using public auto-implemented properties.
    public string Name { get; set; }
    public string Telephone { get; set; }
    public string Email { get; set; }
    public string Role { get; set; } // Stores the user's specific role (Teacher, Admin, Student)

    /// <summary>
    /// Constructor for the base class.
    /// </summary>
    public Person(string name, string tel, string email, string role)
    {
        this.Name = name;
        this.Telephone = tel;
        this.Email = email;
        this.Role = role;
    }

    /// <summary>
    /// Displays the common details of the person.
    /// This method is marked 'virtual' to allow derived classes to override it,
    /// which is crucial for demonstrating Polymorphism.
    /// </summary>
    public virtual void DisplayDetails()
    {
        Console.WriteLine("\n--- Common Information ---");
        Console.WriteLine($"\tName: {Name}");
        Console.WriteLine($"\tTelephone: {Telephone}");
        Console.WriteLine($"\tEmail: {Email}");
        Console.WriteLine($"\tRole: {Role}");
    }
}

// 2. DERIVED CLASSES - Demonstrates Inheritance

#region Derived Classes (Teacher, Admin, Student)

/// <summary>
/// Represents a Teaching Staff member, inheriting common properties from Person.
/// </summary>
public class Teacher : Person
{
    // Teacher-specific properties as per coursework specification.
    public decimal Salary { get; set; }
    public string Subject1 { get; set; }
    public string Subject2 { get; set; }

    /// <summary>
    /// Constructor for Teacher. Calls the base class constructor via 'base()'.
    /// </summary>
    public Teacher(string name, string tel, string email, decimal salary, string sub1, string sub2) 
        : base(name, tel, email, "Teacher")
    {
        this.Salary = salary;
        this.Subject1 = sub1;
        this.Subject2 = sub2;
    }

    /// <summary>
    /// Overrides the base method to display Teacher-specific details (Polymorphism).
    /// </summary>
    public override void DisplayDetails()
    {
        base.DisplayDetails(); // Call base method to show common details first
        Console.WriteLine("\t--- Role-Specific Details (Teacher) ---");
        // Using :C for currency formatting (standard practice)
        Console.WriteLine($"\tSalary: {Salary:C}"); 
        Console.WriteLine($"\tSubjects Taught: {Subject1}, {Subject2}");
    }
}

/// <summary>
/// Represents an Administration Staff member.
/// </summary>
public class Admin : Person
{
    // Admin-specific properties.
    public decimal Salary { get; set; }
    public string EmploymentStatus { get; set; } // Full-time or Part-time
    public int WorkingHours { get; set; }

    /// <summary>
    /// Constructor for Admin.
    /// </summary>
    public Admin(string name, string tel, string email, decimal salary, string status, int hours) 
        : base(name, tel, email, "Admin")
    {
        this.Salary = salary;
        this.EmploymentStatus = status;
        this.WorkingHours = hours;
    }

    /// <summary>
    /// Overrides the base method to display Admin-specific details (Polymorphism).
    /// </summary>
    public override void DisplayDetails()
    {
        base.DisplayDetails();
        Console.WriteLine("\t--- Role-Specific Details (Admin) ---");
        Console.WriteLine($"\tSalary: {Salary:C}");
        Console.WriteLine($"\tEmployment Status: {EmploymentStatus}");
        Console.WriteLine($"\tWeekly Working Hours: {WorkingHours}");
    }
}

/// <summary>
/// Represents a Student.
/// </summary>
public class Student : Person
{
    // Student-specific properties (three subjects).
    public string Subject1 { get; set; }
    public string Subject2 { get; set; }
    public string Subject3 { get; set; }

    /// <summary>
    /// Constructor for Student.
    /// </summary>
    public Student(string name, string tel, string email, string sub1, string sub2, string sub3) 
        : base(name, tel, email, "Student")
    {
        this.Subject1 = sub1;
        this.Subject2 = sub2;
        this.Subject3 = sub3;
    }

    /// <summary>
    /// Overrides the base method to display Student-specific details (Polymorphism).
    /// </summary>
    public override void DisplayDetails()
    {
        base.DisplayDetails();
        Console.WriteLine("\t--- Role-Specific Details (Student) ---");
        Console.WriteLine($"\tSubjects Enrolled: {Subject1}, {Subject2}, {Subject3}");
    }
}
#endregion


// 3. PROGRAM CLASS - Main Application Logic and Data Management


public class Program
{
    // Appropriate Data Structure: List<Person> is used to store an unknown number of objects.
    // It leverages Polymorphism to store instances of all derived classes (Teacher, Admin, Student).
    private static List<Person> userRecords = new List<Person>();
    
    // Fixed list of 5 available subjects
    private static List<string> availableSubjects = new List<string> 
    { 
        "COMP1551", 
        "COMP1662", 
        "COMP1773", 
        "MATH101", 
        "CHEM101" 
    };

    /// <summary>
    /// The main entry point of the Console Application.
    /// Sets up initial data and runs the primary menu loop.
    /// </summary>
    public static void Main(string[] args)
    {
        Console.Title = "DIS - Desktop Information System";
        InitializeData(); 
        
        bool running = true;
        while (running) // Main application loop runs until the user chooses to exit (Case 6).
        {
            DisplayMenu(); 
            Console.Write("Enter your choice (1-6): ");
            string choice = Console.ReadLine();

            // Switch statement handles access to the five required functionalities.
            switch (choice) 
            {
                case "1":
                    AddRecord(); // FR-01: Add new data
                    break;
                case "2":
                    ViewAllRecords(); // FR-02: View all existing data
                    break;
                case "3":
                    ViewRecordsByRole(); // FR-03: View existing data by user group
                    break;
                case "4":
                    EditRecord(); // FR-04: Edit existing data
                    break;
                case "5":
                    DeleteRecord(); // FR-05: Delete existing data
                    break;
                case "6":
                    Console.WriteLine("\nExiting the System. Goodbye!");
                    running = false; // Set flag to exit the while loop
                    break;
                default:
                    Console.WriteLine("\nInvalid choice. Please enter a number between 1 and 6.");
                    break;
            }
            // Pause before returning to the main menu for user readability.
            if(running) 
            {
                Console.WriteLine("\nPress Enter to return to the main menu...");
                Console.ReadLine();
            }
        }
    }

    /// <summary>
    /// Populates the userRecords list with initial sample data for testing.
    /// </summary>
    private static void InitializeData()
    {
        // Adding initial records for testing all three types.
        userRecords.Add(new Teacher("Alice Johnson", "0123456789", "alice@edu.com", 55000.00m, "COMP1551", "COMP1662"));
        userRecords.Add(new Admin("Bob Williams", "0987654321", "bob@edu.com", 38000.00m, "Full-time", 40));
        userRecords.Add(new Student("Charlie Brown", "0112233445", "charlie@std.com", "COMP1551", "COMP1662", "COMP1773"));
        userRecords.Add(new Student("Dana Scully", "0112233446", "dana@std.com", "MATH101", "CHEM101", "BIO101"));
        Console.WriteLine("System Initialized with 4 sample records.");
    }

    /// <summary>
    /// Displays the main text-based menu options.
    /// </summary>
    private static void DisplayMenu()
    {
        Console.Clear();
        Console.WriteLine("=======================================");
        Console.WriteLine("  DESKTOP INFORMATION SYSTEM (DIS)");
        Console.WriteLine("=======================================");
        Console.WriteLine("1. Add New Record");
        Console.WriteLine("2. View All Existing Records");
        Console.WriteLine("3. View Records by User Group (Role)");
        Console.WriteLine("4. Edit Existing Record");
        Console.WriteLine("5. Delete Existing Record");
        Console.WriteLine("6. Exit");
        Console.WriteLine("=======================================");
    }

    /// <summary>
    /// Checks if an email already exists in the system.
    /// </summary>
    private static bool EmailExists(string email)
    {
        return userRecords.Any(p => p.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Checks if a telephone number already exists in the system.
    /// </summary>
    private static bool TelephoneExists(string telephone)
    {
        return userRecords.Any(p => p.Telephone.Equals(telephone, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Checks if a name already exists in the system.
    /// </summary>
    private static bool NameExists(string name)
    {
        return userRecords.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Validates if a subject is in the available subjects list.
    /// </summary>
    private static bool IsValidSubject(string subject)
    {
        return availableSubjects.Contains(subject, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Displays available subjects to the user.
    /// </summary>
    private static void DisplayAvailableSubjects()
    {
        Console.WriteLine("\nAvailable Subjects:");
        foreach (var subject in availableSubjects)
        {
            Console.WriteLine($"  - {subject}");
        }
    }

    /// <summary>
    /// Prompts user to enter a valid subject from the available list.
    /// </summary>
    private static string GetValidSubject(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string subject = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(subject))
            {
                Console.WriteLine("Subject cannot be empty. Please try again.");
                continue;
            }

            if (IsValidSubject(subject))
            {
                return subject;
            }
            else
            {
                Console.WriteLine($"'{subject}' is not a valid subject. ");
                DisplayAvailableSubjects();
            }
        }
    }

    /// <summary>
    /// FR-01: Handles adding a new record based on the user-specified role.
    /// Gathers common and role-specific data.
    /// </summary>
    private static void AddRecord()
    {
        Console.WriteLine("\n--- Add New Record ---");
        Console.Write("Enter Role (Teacher/Admin/Student): ");
        string role = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(role))
        {
            Console.WriteLine("Role cannot be empty.");
            return;
        }

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty.");
            return;
        }

        // Check if name already exists
        if (NameExists(name))
        {
            Console.WriteLine($"Error: A record with name '{name}' already exists. Record addition failed.");
            return;
        }

        Console.Write("Enter Telephone: ");
        string tel = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(tel))
        {
            Console.WriteLine("Telephone cannot be empty.");
            return;
        }

        // Check if telephone already exists
        if (TelephoneExists(tel))
        {
            Console.WriteLine($"Error: A record with telephone '{tel}' already exists. Record addition failed.");
            return;
        }

        Console.Write("Enter Email: ");
        string email = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine("Email cannot be empty.");
            return;
        }

        // Check if email already exists
        if (EmailExists(email))
        {
            Console.WriteLine($"Error: A record with email '{email}' already exists. Record addition failed.");
            return;
        }

        Person newPerson = null;

        // Uses case-insensitive comparison for role selection.
        try
        {
            if (role.Equals("teacher", StringComparison.OrdinalIgnoreCase))
            {
                Console.Write("Enter Salary: ");
                string salaryInput = Console.ReadLine();
                if (!decimal.TryParse(salaryInput, out decimal salary))
                {
                    Console.WriteLine("Invalid salary. Record addition failed.");
                    return;
                }

                string sub1 = GetValidSubject("Enter Subject 1: ");
                string sub2 = GetValidSubject("Enter Subject 2: ");
                newPerson = new Teacher(name, tel, email, salary, sub1, sub2);
            }
            else if (role.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                Console.Write("Enter Salary: ");
                string salaryInput = Console.ReadLine();
                if (!decimal.TryParse(salaryInput, out decimal salary))
                {
                    Console.WriteLine("Invalid salary. Record addition failed.");
                    return;
                }

                Console.Write("Enter Employment Status (Full-time/Part-time): ");
                string status = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(status))
                {
                    Console.WriteLine("Employment status cannot be empty.");
                    return;
                }

                Console.Write("Enter Working Hours per week: ");
                string hoursInput = Console.ReadLine();
                if (!int.TryParse(hoursInput, out int hours))
                {
                    Console.WriteLine("Invalid working hours. Record addition failed.");
                    return;
                }

                newPerson = new Admin(name, tel, email, salary, status, hours);
            }
            else if (role.Equals("student", StringComparison.OrdinalIgnoreCase))
            {
                string sub1 = GetValidSubject("Enter Subject 1: ");
                string sub2 = GetValidSubject("Enter Subject 2: ");
                string sub3 = GetValidSubject("Enter Subject 3: ");
                newPerson = new Student(name, tel, email, sub1, sub2, sub3);
            }

            if (newPerson != null)
            {
                userRecords.Add(newPerson);
                Console.WriteLine($"\nSuccessfully added new {newPerson.Role} record for {name}.");
            }
            else
            {
                Console.WriteLine("\nInvalid role entered. Record addition failed.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}. Record addition failed.");
        }
    }

    /// <summary>
    /// FR-02: Displays all records currently stored in the system.
    /// Demonstrates Polymorphism by calling DisplayDetails() on each Person object.
    /// </summary>
    private static void ViewAllRecords()
    {
        Console.WriteLine("\n--- VIEW ALL EXISTING RECORDS ---");
        if (userRecords.Count == 0)
        {
            Console.WriteLine("The system currently holds no records.");
            return;
        }

        // Loop through the list and display details.
        for (int i = 0; i < userRecords.Count; i++)
        {
            Console.WriteLine($"\n==== RECORD ID: {i} ===="); // Display ID for editing/deleting
            userRecords[i].DisplayDetails(); // Polymorphic call: executes the correct override method
            Console.WriteLine("=======================");
        }
    }

    /// <summary>
    /// FR-03: Displays records filtered by a user-specified role.
    /// </summary>
    private static void ViewRecordsByRole()
    {
        Console.WriteLine("\n--- View Records by Role ---");
        Console.Write("Enter role to filter (Teacher/Admin/Student): ");
        string roleFilter = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(roleFilter))
        {
            Console.WriteLine("Filter cannot be empty.");
            return;
        }

        int count = 0;
        // Loop through the records and check the Role property for filtering.
        for (int i = 0; i < userRecords.Count; i++)
        {
            if (userRecords[i].Role.Equals(roleFilter, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"\n==== RECORD ID: {i} ====");
                userRecords[i].DisplayDetails(); // Polymorphic call
                Console.WriteLine("=======================");
                count++;
            }
        }

        if (count == 0)
        {
            Console.WriteLine($"\nNo records found for role '{roleFilter}'.");
        }
    }

    /// <summary>
    /// FR-04: Allows the user to select a record by ID and edit its properties.
    /// This requires casting the Person object to its specific derived type (Teacher/Admin/Student) 
    /// to update role-specific fields. Includes robust input handling for numbers.
    /// </summary>
    private static void EditRecord()
    {
        Console.WriteLine("\n--- Edit Existing Record ---");
        Console.Write("Enter ID of the record to edit (View all records first to find ID): ");

        if (int.TryParse(Console.ReadLine(), out int index) && index >= 0 && index < userRecords.Count)
        {
            Person personToEdit = userRecords[index];

            Console.WriteLine($"\n--- Current Details (ID: {index}) ---");
            personToEdit.DisplayDetails();
            Console.WriteLine("\n--- Enter NEW value (Leave blank to keep old value) ---");

            // 1. Edit Base Class (Person) Properties
            Console.Write($"New Name (Current: {personToEdit.Name}): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName)) personToEdit.Name = newName;

            Console.Write($"New Telephone (Current: {personToEdit.Telephone}): ");
            string newTel = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newTel)) personToEdit.Telephone = newTel;

            Console.Write($"New Email (Current: {personToEdit.Email}): ");
            string newEmail = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newEmail)) personToEdit.Email = newEmail;

            // 2. Edit Derived Class (Role-Specific) Properties using 'is' pattern matching
            
            try
            {
                // Check if the object is a Teacher
                if (personToEdit is Teacher teacher) 
                {
                    Console.WriteLine("\n--- Editing Teacher Details ---");
                    // Using TryParse for safe decimal input
                    Console.Write($"New Salary (Current: {teacher.Salary:C}): ");
                    string salaryInput = Console.ReadLine();
                    if (decimal.TryParse(salaryInput, out decimal newSalary)) teacher.Salary = newSalary;
                    else if (!string.IsNullOrWhiteSpace(salaryInput)) Console.WriteLine("Invalid salary input. Value retained.");

                    Console.Write($"New Subject 1 (Current: {teacher.Subject1}): ");
                    string newSub1 = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newSub1)) teacher.Subject1 = newSub1;

                    Console.Write($"New Subject 2 (Current: {teacher.Subject2}): ");
                    string newSub2 = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newSub2)) teacher.Subject2 = newSub2;
                }
                // Check if the object is an Admin
                else if (personToEdit is Admin admin)
                {
                    Console.WriteLine("\n--- Editing Admin Details ---");
                    Console.Write($"New Salary (Current: {admin.Salary:C}): ");
                    string salaryInput = Console.ReadLine();
                    if (decimal.TryParse(salaryInput, out decimal newSalary)) admin.Salary = newSalary;
                    else if (!string.IsNullOrWhiteSpace(salaryInput)) Console.WriteLine("Invalid salary input. Value retained.");
                    
                    Console.Write($"New Employment Status (Current: {admin.EmploymentStatus}): ");
                    string newStatus = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newStatus)) admin.EmploymentStatus = newStatus;

                    // Using TryParse for safe integer input
                    Console.Write($"New Working Hours (Current: {admin.WorkingHours}): ");
                    string hoursInput = Console.ReadLine();
                    if (int.TryParse(hoursInput, out int newHours)) admin.WorkingHours = newHours;
                    else if (!string.IsNullOrWhiteSpace(hoursInput)) Console.WriteLine("Invalid hours input. Value retained.");
                }
                // Check if the object is a Student
                else if (personToEdit is Student student)
                {
                    Console.WriteLine("\n--- Editing Student Details ---");
                    Console.Write($"New Subject 1 (Current: {student.Subject1}): ");
                    string newSub1 = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newSub1)) student.Subject1 = newSub1;
                    
                    Console.Write($"New Subject 2 (Current: {student.Subject2}): ");
                    string newSub2 = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newSub2)) student.Subject2 = newSub2;
                    
                    Console.Write($"New Subject 3 (Current: {student.Subject3}): ");
                    string newSub3 = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newSub3)) student.Subject3 = newSub3;
                }

                Console.WriteLine($"\nSuccessfully updated record ID {index} ({personToEdit.Name}).");
            }
            catch (Exception ex)
            {
                // General error handling during the edit process.
                Console.WriteLine($"\nAn unexpected error occurred during edit: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Invalid ID or ID is out of range. Edit operation failed.");
        }
    }

    /// <summary>
    /// FR-05: Allows the user to select a record by ID and delete it from the list.
    /// This directly modifies the underlying data structure (List<Person>).
    /// </summary>
    private static void DeleteRecord()
    {
        Console.WriteLine("\n--- Delete Existing Record ---");
        Console.Write("Enter ID of the record to delete (View all records first to find ID): ");

        if (int.TryParse(Console.ReadLine(), out int index))
        {
            // Check if the ID is within the valid range of the list.
            if (index >= 0 && index < userRecords.Count)
            {
                string nameToDelete = userRecords[index].Name;
                userRecords.RemoveAt(index); // Remove the object from the data structure.
                Console.WriteLine($"\nSuccessfully deleted record ID {index} ({nameToDelete}).");
            }
            else
            {
                Console.WriteLine("ID is out of range. No record deleted.");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a numerical ID.");
        }
    }
}
