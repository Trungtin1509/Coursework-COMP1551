using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using System.Text;

namespace DesktopInformationSystem
{
    // ============================================================
    // BASE CLASS: Person
    // Represents a generic person in the system (common attributes
    // shared by Teachers, Admins and Students).
    // ============================================================
    public abstract class Person
    {
        public string Id { get; } // Sequential, system-generated ID

        private string name;
        private string telephone;
        private string email;
        private string role;

        // -------------------------
        // Common properties
        // -------------------------

        public string Name
        {
            get => name;
            set => name = value?.Trim() ?? "";
        }

        public string Telephone
        {
            get => telephone;
            set => telephone = value?.Trim() ?? "";
        }

        public string Email
        {
            get => email;
            set => email = value?.Trim() ?? "";
        }

        public string Role
        {
            get => role;
            protected set => role = value; // Only derived classes are allowed to set Role
        }

        // Constructor for common person data
        public Person(string name, string telephone, string email, string id)
        {
            Id = id;
            Name = name;
            Telephone = telephone;
            Email = email;
            Role = "Person";
        }

        // Returns a short one-line summary of the record
        public virtual string GetSummary()
        {
            return $"{Name} | {Role} | {Email} | {Telephone} | ID: {Id}";
        }

        // Prints detailed person information to the console
        public virtual void PrintDetails()
        {
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"ID        : {Id}");
            Console.WriteLine($"Name      : {Name}");
            Console.WriteLine($"Role      : {Role}");
            Console.WriteLine($"Email     : {Email}");
            Console.WriteLine($"Telephone : {Telephone}");
        }

        // Allows editing of common fields (Name, Telephone, Email)
        // Leaving an input blank keeps the current value.
        public virtual void Edit()
        {
            // --- Name: must not contain digits; diacritics and spaces are allowed ---
            while (true)
            {
                Console.WriteLine();
                Console.Write("Name: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    // Keep current value
                    break;
                }
                if (!input.Any(char.IsDigit))
                {
                    Name = input.Trim();
                    break;
                }
                Console.WriteLine("Error: Name must not contain numbers. Please try again.");
            }

            // --- Telephone: must contain digits only ---
            while (true)
            {
                Console.Write("Telephone: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    // Keep current value
                    break;
                }
                if (input.All(char.IsDigit))
                {
                    Telephone = input.Trim();
                    break;
                }
                Console.WriteLine("Error: Telephone must contain only numbers. Please try again.");
            }

            // --- Email: must contain '@' and end with '.com' ---
            while (true)
            {
                Console.Write("Email: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    // Keep current value
                    break;
                }
                if (input.Contains("@") && input.EndsWith(".com"))
                {
                    Email = input.Trim();
                    break;
                }
                Console.WriteLine("Error: Email must contain '@' and end with '.com'. Please try again.");
            }
        }
    }

    // ============================================================
    // DERIVED CLASS: Teacher
    // Stores additional information specific to teaching staff.
    // ============================================================
    public class Teacher : Person
    {
        private decimal salary;
        private string subject1;
        private string subject2;

        public decimal Salary
        {
            get => salary;
            set => salary = (value >= 0) ? value : 0; // Protect against negative salary
        }

        public string Subject1
        {
            get => subject1;
            set => subject1 = value?.Trim() ?? "";
        }

        public string Subject2
        {
            get => subject2;
            set => subject2 = value?.Trim() ?? "";
        }

        public Teacher(string name, string telephone, string email,
                       decimal salary, string subject1, string subject2, string id)
            : base(name, telephone, email, id)
        {
            Role = "Teacher";
            Salary = salary;
            Subject1 = subject1;
            Subject2 = subject2;
        }

        public override string GetSummary()
        {
            return $"{Name} | {Role} | Email: {Email} | Telephone: {Telephone} | ID: {Id}";
        }

        public override void PrintDetails()
        {
            base.PrintDetails();
            Console.WriteLine($"Salary    : {Salary:C}");
            Console.WriteLine($"Subject 1 : {Subject1}");
            Console.WriteLine($"Subject 2 : {Subject2}");
            Console.WriteLine("--------------------------------------------------");
        }

        // Extends the base Edit() by adding Teacher-specific fields
        public override void Edit()
        {
            // Edit common fields
            base.Edit();

            // --- Salary: non-negative decimal ---
            while (true)
            {
                Console.Write("Salary: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    // Keep current value
                    break;
                }
                if (decimal.TryParse(input, out decimal s) && s >= 0)
                {
                    Salary = s;
                    break;
                }
                Console.WriteLine("Error: Salary must be a non-negative number. Please try again.");
            }

            // --- Subjects ---
            Console.Write("Subject 1: ");
            string subj1 = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(subj1)) Subject1 = subj1.Trim();

            Console.Write("Subject 2: ");
            string subj2 = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(subj2)) Subject2 = subj2.Trim();
        }
    }

    // ============================================================
    // DERIVED CLASS: Admin
    // Stores additional information specific to administration staff.
    // ============================================================
    public class Admin : Person
    {
        private decimal salary;
        private bool isFullTime;
        private int workingHours; // Hours per week

        public decimal Salary
        {
            get => salary;
            set => salary = (value >= 0) ? value : 0;
        }

        public bool IsFullTime
        {
            get => isFullTime;
            set => isFullTime = value;
        }

        public int WorkingHours
        {
            get => workingHours;
            set => workingHours = (value >= 0) ? value : 0;
        }

        public Admin(string name, string telephone, string email,
                     decimal salary, bool isFullTime, int workingHours, string id)
            : base(name, telephone, email, id)
        {
            Role = "Admin";
            Salary = salary;
            IsFullTime = isFullTime;
            WorkingHours = workingHours;
        }

        public override string GetSummary()
        {
            string ft = IsFullTime ? "Full-time" : "Part-time";
            return $"{Name} | {Role} | Email: {Email} | Telephone: {Telephone} | ID: {Id}";
        }

        public override void PrintDetails()
        {
            base.PrintDetails();
            Console.WriteLine($"Salary    : {Salary:C}");
            Console.WriteLine($"Employment: {(IsFullTime ? "Full-time" : "Part-time")}");
            Console.WriteLine($"Work Hours: {WorkingHours} per week");
            Console.WriteLine("--------------------------------------------------");
        }

        // Extends the base Edit() by adding Admin-specific fields
        public override void Edit()
        {
            // Edit common fields
            base.Edit();

            // --- Salary: non-negative decimal ---
            while (true)
            {
                Console.Write("Salary: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    // Keep current value
                    break;
                }
                if (decimal.TryParse(input, out decimal s) && s >= 0)
                {
                    Salary = s;
                    break;
                }
                Console.WriteLine("Error: Salary must be a non-negative number. Please try again.");
            }

            // --- Employment type: Full-time / Part-time ---
            Console.Write("Is Full-Time (y/n): ");
            string isFullTimeInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(isFullTimeInput))
            {
                IsFullTime = isFullTimeInput.Trim().ToLower().StartsWith("y");
            }

            // --- Working hours: non-negative integer ---
            while (true)
            {
                Console.Write("Working Hours: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    // Keep current value
                    break;
                }
                if (int.TryParse(input, out int h) && h >= 0)
                {
                    WorkingHours = h;
                    break;
                }
                Console.WriteLine("Error: Working Hours must be a non-negative integer. Please try again.");
            }
        }
    }

    // ============================================================
    // DERIVED CLASS: Student
    // Stores additional information specific to students.
    // ============================================================
    public class Student : Person
    {
        private string subject1;
        private string subject2;
        private string subject3;

        public string Subject1
        {
            get => subject1;
            set => subject1 = value?.Trim() ?? "";
        }

        public string Subject2
        {
            get => subject2;
            set => subject2 = value?.Trim() ?? "";
        }

        public string Subject3
        {
            get => subject3;
            set => subject3 = value?.Trim() ?? "";
        }

        public Student(string name, string telephone, string email,
                       string subject1, string subject2, string subject3, string id)
            : base(name, telephone, email, id)
        {
            Role = "Student";
            Subject1 = subject1;
            Subject2 = subject2;
            Subject3 = subject3;
        }

        public override string GetSummary()
        {
            return $"{Name} | {Role} | Email: {Email} | Telephone: {Telephone} | ID: {Id}";
        }

        public override void PrintDetails()
        {
            base.PrintDetails();
            Console.WriteLine($"Subject 1 : {Subject1}");
            Console.WriteLine($"Subject 2 : {Subject2}");
            Console.WriteLine($"Subject 3 : {Subject3}");
            Console.WriteLine("--------------------------------------------------");
        }

        // Extends the base Edit() by adding Student-specific fields
        public override void Edit()
        {
            // Edit common fields
            base.Edit();

            // --- Subjects ---
            Console.Write("Subject 1: ");
            string subj1 = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(subj1)) Subject1 = subj1.Trim();

            Console.Write("Subject 2: ");
            string subj2 = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(subj2)) Subject2 = subj2.Trim();

            Console.Write("Subject 3: ");
            string subj3 = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(subj3)) Subject3 = subj3.Trim();
        }
    }

    // ============================================================
    // PROGRAM CLASS
    // Console-based Desktop Information System
    // Provides CRUD operations and simple reporting for all roles.
    // ============================================================
    public static class Program
    {
        // In-memory storage of all people in the system
        private static List<Person> People = new List<Person>();

        // Next numeric ID to assign; formatted as 3 digits (001, 002, …)
        private static int CurrentId = 1;

        [STAThread]
        public static void Main(string[] args)
        {
            // Enable Unicode input/output so Vietnamese characters display correctly
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Seed initial data for demonstration and testing
            SeedSampleData();

            bool exit = false;
            while (!exit)
            {
                PrintHeader();
                PrintMainMenu();
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                Console.Clear();

                switch ((choice ?? "").Trim())
                {
                    case "1":
                        AddNewRecord();
                        break;
                    case "2":
                        ViewAllRecords();
                        break;
                    case "3":
                        ViewByRole();
                        break;
                    case "4":
                        EditRecord();
                        break;
                    case "5":
                        DeleteRecord();
                        break;
                    case "6":
                        SearchRecordByName();
                        break;
                    case "7":
                        CountByRole();
                        break;
                    case "8":
                        ExportRecordsToFile();
                        break;
                    case "9":
                        Console.WriteLine("Exiting program. Goodbye!");
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please enter a number between 1 and 9.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress Enter to return to main menu...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        // Prints application banner and current record count
        private static void PrintHeader()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("  Desktop Information System - COMP1551");
            Console.WriteLine("==============================================");
            Console.WriteLine();
            Console.WriteLine($"Count records in the system: {People.Count}");
            Console.WriteLine();
        }

        // Prints the main menu options
        private static void PrintMainMenu()
        {
            Console.WriteLine("Main Menu:");
            Console.WriteLine("1. Add New Record");
            Console.WriteLine("2. View All Existing Records");
            Console.WriteLine("3. View Records By Role");
            Console.WriteLine("4. Edit Existing Record");
            Console.WriteLine("5. Delete Existing Record");
            Console.WriteLine("6. Search Record By Name");
            Console.WriteLine("7. Count Records By Role");
            Console.WriteLine("8. Export Records To File");
            Console.WriteLine("9. Exit");
            Console.WriteLine();
        }

        // ========================================================
        // CREATE: Add new records
        // ========================================================
        private static void AddNewRecord()
        {
            Console.Clear();
            Console.WriteLine("--- Add New Record ---");
            Console.WriteLine();
            Console.WriteLine("Select role to add:");
            Console.WriteLine("1. Teacher");
            Console.WriteLine("2. Admin");
            Console.WriteLine("3. Student");
            Console.WriteLine();
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            switch ((choice ?? "").Trim())
            {
                case "1":
                    AddTeacher();
                    break;
                case "2":
                    AddAdmin();
                    break;
                case "3":
                    AddStudent();
                    break;
                default:
                    Console.WriteLine("Invalid role selection. Returning to main menu.");
                    break;
            }
        }

        // Adds a new Teacher record (with uniqueness checks for telephone and email)
        private static void AddTeacher()
        {
            Console.Clear();
            Console.WriteLine("----- Adding new Teacher -----");
            Console.WriteLine();

            string name = PromptValidName("Name: ");
            string telephone = PromptUniqueTelephoneForRole("Teacher", "Telephone: ");
            string email = PromptUniqueEmailForRole("Teacher", "Email: ");
            decimal salary = PromptDecimal("Salary: ");
            string subj1 = PromptNonEmpty("Subject 1: ");
            string subj2 = PromptNonEmpty("Subject 2: ");

            string id = CurrentId.ToString("D3");
            CurrentId++;

            Teacher t = new Teacher(name, telephone, email, salary, subj1, subj2, id);
            People.Add(t);
            Console.WriteLine();
            Console.WriteLine("Teacher added successfully.");
        }

        // Adds a new Admin record (with uniqueness checks for telephone and email)
        private static void AddAdmin()
        {
            Console.Clear();
            Console.WriteLine("----- Adding new Admin -----");
            Console.WriteLine();

            string name = PromptValidName("Name: ");
            string telephone = PromptUniqueTelephoneForRole("Admin", "Telephone: ");
            string email = PromptUniqueEmailForRole("Admin", "Email: ");
            decimal salary = PromptDecimal("Salary: ");

            bool isFT = PromptYesNo("Is Full-Time? (y/n): ");
            int hours = PromptInt("Working hours per week: ");

            string id = CurrentId.ToString("D3");
            CurrentId++;

            Admin a = new Admin(name, telephone, email, salary, isFT, hours, id);
            People.Add(a);
            Console.WriteLine();
            Console.WriteLine("Admin added successfully.");
        }

        // Adds a new Student record (with uniqueness checks for telephone and email)
        private static void AddStudent()
        {
            Console.Clear();
            Console.WriteLine("----- Adding new Student -----");
            Console.WriteLine();

            string name = PromptValidName("Name: ");
            string telephone = PromptUniqueTelephoneForRole("Student", "Telephone: ");
            string email = PromptUniqueEmailForRole("Student", "Email: ");
            string subj1 = PromptNonEmpty("Subject 1: ");
            string subj2 = PromptNonEmpty("Subject 2: ");
            string subj3 = PromptNonEmpty("Subject 3: ");

            string id = CurrentId.ToString("D3");
            CurrentId++;

            Student s = new Student(name, telephone, email, subj1, subj2, subj3, id);
            People.Add(s);
            Console.WriteLine();
            Console.WriteLine("Student added successfully.");
        }

        // Ensures telephone is unique within a specific role (Teacher/Admin/Student)
        private static string PromptUniqueTelephoneForRole(string role, string prompt)
        {
            while (true)
            {
                string tel = PromptValidTelephone(prompt); // Valid (digits only, non-empty)

                bool exists = People.Any(p =>
                    p.Role == role &&
                    p.Telephone == tel);

                if (!exists)
                    return tel;

                Console.WriteLine(
                    $"Telephone '{tel}' already exists. Please enter a different number.");
            }
        }

        // Ensures email is unique within a specific role (case-insensitive)
        private static string PromptUniqueEmailForRole(string role, string prompt)
        {
            while (true)
            {
                string email = PromptValidEmail(prompt); // Valid format

                bool exists = People.Any(p =>
                    p.Role == role &&
                    string.Equals(p.Email, email, StringComparison.OrdinalIgnoreCase));

                if (!exists)
                    return email;

                Console.WriteLine(
                    $"Email '{email}' already exists. Please enter a different email.");
            }
        }

        // ========================================================
        // READ: View records
        // ========================================================
        private static void ViewAllRecords()
        {
            Console.Clear();
            Console.WriteLine("--- View All Records ---");
            Console.WriteLine();
            if (!People.Any())
            {
                Console.WriteLine("No records found.");
                return;
            }

            int idx = 1;
            foreach (var p in People)
            {
                Console.WriteLine($"{idx}. {p.GetSummary()}");
                idx++;
            }

            Console.WriteLine();
            Console.Write("Enter record number to view details, or press Enter to return: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int sel) && sel >= 1 && sel <= People.Count)
            {
                Console.Clear();
                People[sel - 1].PrintDetails();
            }
        }

        // Shows records filtered by role (Teacher/Admin/Student)
        private static void ViewByRole()
        {
            Console.Clear();
            Console.WriteLine("--- View By Role ---");
            Console.WriteLine();
            Console.WriteLine("Select role:");
            Console.WriteLine("1. Teacher");
            Console.WriteLine("2. Admin");
            Console.WriteLine("3. Student");
            Console.WriteLine();
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            string role = choice switch
            {
                "1" => "Teacher",
                "2" => "Admin",
                "3" => "Student",
                _ => null
            };

            if (role == null)
            {
                Console.Clear();
                Console.WriteLine("Invalid selection. Returning to main menu...");
                return;
            }

            var results = People.Where(p => p.Role == role).ToList();
            Console.Clear();

            if (!results.Any())
            {
                Console.WriteLine($"No records found for role: {role}");
                return;
            }

            Console.WriteLine($"--- Records for Role: {role} ---");
            Console.WriteLine();
            int idx = 1;
            foreach (var p in results)
            {
                Console.WriteLine($"{idx}. {p.GetSummary()}");
                idx++;
            }

            Console.WriteLine();
            Console.Write("Enter record number to view details, or press Enter to return: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int sel) && sel >= 1 && sel <= results.Count)
            {
                Console.Clear();
                results[sel - 1].PrintDetails();
            }
        }

        // ========================================================
        // UPDATE: Edit existing records
        // ========================================================
        private static void EditRecord()
        {
            Console.Clear();
            Console.WriteLine("----- Edit Existing Record -----");
            Console.WriteLine();
            if (!People.Any())
            {
                Console.WriteLine("No records to edit.");
                return;
            }

            int idx = 1;
            foreach (var p in People)
            {
                Console.WriteLine($"{idx}. {p.GetSummary()}");
                idx++;
            }

            Console.WriteLine();
            int sel = PromptIntInRange("Enter record number to edit: ", 1, People.Count);
            var person = People[sel - 1];

            Console.Clear();
            Console.WriteLine("\nCurrent details:");
            person.PrintDetails();

            Console.WriteLine("\nNow edit the record(leave blank to keep current value):");
            person.Edit();

            Console.Clear();
            Console.WriteLine("\nRecord updated successfully. New details:");
            person.PrintDetails();
        }

        // ========================================================
        // DELETE: Remove records
        // ========================================================
        private static void DeleteRecord()
        {
            Console.Clear();
            Console.WriteLine("--- Delete Existing Record ---");
            Console.WriteLine();
            if (!People.Any())
            {
                Console.WriteLine("No records to delete.");
                return;
            }

            int idx = 1;
            foreach (var p in People)
            {
                Console.WriteLine($"{idx}. {p.GetSummary()}");
                idx++;
            }

            Console.WriteLine();
            int sel = PromptIntInRange("Enter record number to delete: ", 1, People.Count);
            var person = People[sel - 1];

            Console.Clear();
            Console.WriteLine("\nSelected record:");
            person.PrintDetails();

            bool confirm = PromptYesNo("Are you sure you want to delete this record? (y/n): ");
            if (confirm)
            {
                People.RemoveAt(sel - 1);
                Console.WriteLine("Record deleted.");
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }
        }

        // ========================================================
        // SEARCH: Find records by name
        // ========================================================
        private static void SearchRecordByName()
        {
            Console.Clear();
            Console.WriteLine("--- Search Record By Name ---");
            Console.WriteLine();
            Console.Write("Enter name to search: ");
            string searchName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(searchName))
            {
                Console.WriteLine("Search text cannot be empty.");
                return;
            }

            searchName = searchName.Trim().ToLower();

            var results = People
                .Where(p => !string.IsNullOrWhiteSpace(p.Name) &&
                            p.Name.ToLower().Contains(searchName))
                .ToList();

            if (!results.Any())
            {
                Console.WriteLine("No records found matching the name.");
                return;
            }

            Console.Clear();
            Console.WriteLine($"Found {results.Count} record(s):");
            Console.WriteLine();
            int idx = 1;
            foreach (var p in results)
            {
                Console.WriteLine($"{idx}. {p.GetSummary()}");
                idx++;
            }

            Console.WriteLine();
            Console.Write("Enter record number to view details, or press Enter to return: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int sel) && sel >= 1 && sel <= results.Count)
            {
                Console.Clear();
                results[sel - 1].PrintDetails();
            }
        }

        // ========================================================
        // REPORTING: Count records by role
        // ========================================================
        private static void CountByRole()
        {
            Console.Clear();
            Console.WriteLine("--- Count Records By Role ---");
            Console.WriteLine();
            var roleCounts = People.GroupBy(p => p.Role)
                                   .Select(group => new { Role = group.Key, Count = group.Count() });

            foreach (var roleCount in roleCounts)
            {
                Console.WriteLine($"{roleCount.Role}: {roleCount.Count}");
            }
        }

        // ========================================================
        // EXPORT: Write record summaries to a text file
        // ========================================================
        private static void ExportRecordsToFile()
        {
            Console.Clear();
            Console.WriteLine("--- Export Records To File ---");
            Console.WriteLine();

            // Use Windows Forms SaveFileDialog to allow user to pick location
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Choose where to save exported records";
                saveDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveDialog.FileName = "ExportedRecords.txt";

                var result = saveDialog.ShowDialog();

                if (result != DialogResult.OK || string.IsNullOrWhiteSpace(saveDialog.FileName))
                {
                    Console.WriteLine("Export cancelled by user.");
                    return;
                }

                string filePath = saveDialog.FileName;

                try
                {
                    using (var writer = new StreamWriter(filePath))
                    {
                        foreach (var person in People)
                        {
                            writer.WriteLine(person.GetSummary());
                        }
                    }

                    Console.WriteLine("Records successfully exported to:");
                    Console.WriteLine(filePath);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error exporting records: {ex.Message}");
                }
            }
        }

        // ========================================================
        // INPUT HELPERS: Validation and parsing utilities
        // ========================================================
        private static string PromptValidName(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                // Name must not be empty and must not contain digits
                if (!string.IsNullOrWhiteSpace(input) &&
                    !input.Any(char.IsDigit))
                {
                    return input;
                }

                Console.WriteLine("Name must not contain numbers. Please try again.");
            }
        }

        private static string PromptValidTelephone(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input) && input.All(char.IsDigit))
                    return input;

                Console.WriteLine("Telephone must only contain numbers. Please try again.");
            }
        }

        private static string PromptValidEmail(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input) &&
                    input.Contains('@') &&
                    input.EndsWith(".com"))
                    return input;

                Console.WriteLine("Email must contain '@' and end with '.com'. Please try again.");
            }
        }

        private static string PromptNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        private static decimal PromptDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (decimal.TryParse(input, out decimal val) && val >= 0)
                    return val;

                Console.WriteLine("Invalid value. Please enter a non-negative number.");
            }
        }

        private static int PromptInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int val) && val >= 0) return val;

                Console.WriteLine("Invalid integer. Please enter a non-negative integer.");
            }
        }

        private static int PromptIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int val) && val >= min && val <= max) return val;

                Console.WriteLine($"Invalid input. Enter a number between {min} and {max}.");
            }
        }

        private static bool PromptYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim().ToLower() ?? "";
                if (input.StartsWith("y")) return true;
                if (input.StartsWith("n")) return false;
                Console.WriteLine("Please enter 'y' or 'n'.");
            }
        }

        // ========================================================
        // INITIAL DATA: Pre-populate the system with 3 example records
        // ========================================================
        private static void SeedSampleData()
        {
            People.Add(new Teacher("Alice Nguyen", "0123456789", "alice@example.com",
                2500m, "Mathematics", "Physics", "001"));
            People.Add(new Admin("Bob Tran", "0987654321", "bob@example.com",
                1800m, true, 40, "002"));
            People.Add(new Student("Charlie Le", "0112233445", "charlie@example.com",
                "Biology", "Chemistry", "English", "003"));

            CurrentId = 4;
        }
    }
}
