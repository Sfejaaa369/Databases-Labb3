using Labb3.Data;
using Labb3.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Data.Common;

namespace Labb3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool showMenu = true;
            while (showMenu)
            {
                Console.WriteLine("What do you wish to do?\n" +
                    "[1] Get all students\n" +
                    "[2] Get all students from a specific class\n" +
                    "[3] Add new students\n" +
                    "[4] Get staff information\n" +
                    "[5] Add new staff\n" +
                    "[6] Show how many teachers work per department\n" +
                    "[7] Show all student information\n" +
                    "[8] Show all active courses\n" +
                    "[9] Grade a student\n" +
                    "[0] End program");
                if (int.TryParse(Console.ReadLine(), out int menuChoice))
                {
                    switch (menuChoice)
                    {
                        case 1: //get all students
                            GetAllStudents();
                            break;

                        case 2: //get all students from a specific class
                            GetStudentsFromChosenClass();
                            break;

                        case 3: //add new students
                            AddNewStudent();
                            break;

                        case 4: //get staff information
                            GetStaffInformation();
                            break;

                        case 5: //add new staff
                            AddNewStaff();
                            break;

                        case 6: //Show how many teachers work per department
                            ShowTeachersPerDepartment();
                            break;

                        case 7: //Show all student information
                            break;

                        case 8: //Show all active courses
                            break;

                        case 9: //Grade a student
                            break;

                        case 0: //end program
                            showMenu = false;
                            break;

                        default: //if user input is not 1-6
                            Console.WriteLine("Oops, please choose a valid number.");
                            break;
                    }
                }
                else //if user input is not a number
                {
                    Console.WriteLine("Oops, please choose a number!");
                }
            }
        }


        //----------methods for case 1: get all students----------//

        // Method for getting all students and sorting them by first or last name
        public static void GetAllStudents()
        {
            string sortChoice = GetSortChoice(); //separate method to ask if they wish to sort on first or last name

            List<Student> students = OrderStudents(sortChoice); //separate method to create a list of ordered students

            DisplayStudents(students, sortChoice); //separate method for displaying the list with all students, sorted
        }


        //method for getting the choice to sort on first or last name
        public static string GetSortChoice()
        {
            string userChoiceName = ""; //start with an empty string

            //as long as the user has not written first or last, the loop continues
            while (userChoiceName != "first" && userChoiceName != "last")
            {
                Console.WriteLine("Do you wish to see the students ordered by first or last name?\n" +
                    "Please enter 'first' or 'last':");

                userChoiceName = Console.ReadLine().ToLower(); //save user input + ensure it works with(out) capital letters

                if (userChoiceName != "first" && userChoiceName != "last") //write error message is user input is not valid
                {
                    Console.WriteLine("Invalid choice. Please try again.\n");
                }
            }

            return userChoiceName;
        }

        //method to create the ordered students list
        public static List<Student> OrderStudents(string sortChoice)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            if (sortChoice == "first") //if user input is 'first'
            {
                //return a list of students ordered by their first name
                return context.Students
                    .OrderBy(student => student.FirstName)
                    .ToList();
            }
            else //if user input is 'last'
                 //we don't need to check here if sortChoice = last, since we already check the input in GetSortChoice method
            {
                //return a list of students ordered by their last name
                return context.Students
                .OrderBy(student => student.LastName)
                .ToList();
            }

        }

        //method for displaying all students
        public static void DisplayStudents(List<Student> students, string sortChoice)
        {
            Console.Clear();
            Console.WriteLine($"Student list ordered by {sortChoice} name:\n");

            foreach (Student student in students)
            {
                Console.WriteLine($"{student.FirstName} {student.LastName}");
            }

            Console.ReadKey();
            Console.Clear();
        }


        //----------methods for case 2: get all students from a specific class----------//

        //method for showing all students and sort them by chosen class
        public static void GetStudentsFromChosenClass()
        {
            var classId = GetClassChoice(); //ask user which class they wish to see students of
            var sortChoice = GetSortChoice(); //ask user how they wish to sort the students (first or last name)
            var students = GetStudentsInClass(classId, sortChoice); //get students lists of the chosen class and order
            DisplayStudentsInClass(students, classId, sortChoice); //write out the students from the chosen class in the chosen order
        }


        //method for showing list with all classes
        public static void ShowAllClasses()
        {
            Console.Clear();
            Console.WriteLine("Overview of all classes:");

            using var context = new SveaSchoolDBContext();
            var classesList = context.Classes.ToList();

            foreach (Class Classes in classesList)
            {
                Console.WriteLine($"{Classes.ClassId}. {Classes.ClassName}");
            }
        }

        //method to let user choose the class they wish to see students of
        public static int GetClassChoice()
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            int classId; //set classId as empty

            Console.Clear();
            ShowAllClasses(); //separate method that shows an overview of all classes

            while (true)
            {
                Console.WriteLine("\nWhich class do you wish to see?\n" + //ask user which class they wish to see students of
                    "Enter Class ID:");

                if (int.TryParse(Console.ReadLine(), out classId))
                {
                    //check if user input exists as a classId
                    var classExists = context.Classes
                        .Any(currentClass => currentClass.ClassId == classId);

                    if (classExists) //if user input is a valid classId, we return the classId value
                    {
                        return classId;
                    }
                }
                //if user input is not valid classId, let user try again
                Console.WriteLine("\nInvalid class ID. Please try again.");
            }
        }

        //method for getting all students
        public static List<Student> GetStudentsInClass(int classId, string sortChoice)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            //get all students with the chosen classId
            if (sortChoice == "first") //sorted by first name
            {
                return context.Students
                    .Where(student => student.ClassId == classId)
                    .OrderBy(student => student.FirstName)
                    .ToList();
            }
            else //sorted by last name
            {
                return context.Students
                    .Where(student => student.ClassId == classId)
                    .OrderBy(student => student.LastName)
                    .ToList();
            }
        }


        //method to display the students from the chosen class
        public static void DisplayStudentsInClass(List<Student> students, int classId, string sortChoice)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            //first or firstordefault both work, but have different error handling (felhantering)
            //we have already checked if the classId is valid in GetClassChoice method
            var chosenClass = context.Classes
                .First(currentClass => currentClass.ClassId == classId);
            
            Console.Clear();
            Console.WriteLine($"Students in class {chosenClass.ClassName}:\n");

            foreach (Student student in students)
            {
                Console.WriteLine($"Students in class {chosenClass.ClassName}, ordered by {sortChoice} name:\n");
            }

            Console.ReadKey();
            Console.Clear();
        }


        //----------methods for case 3: add new students----------//

        //method for adding new student
        public static void AddNewStudent()
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            Student newStudent = GetStudentInfo();
            context.Students.Add(newStudent);
            context.SaveChanges();

            Console.WriteLine($"Student {newStudent.FirstName} {newStudent.LastName} was successfully added!");

            Console.ReadKey();
            Console.Clear();
        }


        //method for getting all the info about the student that's to be added
        public static Student GetStudentInfo()
        {
            //ask user for data about student and validate it via separate ValidateStringInput method
            string firstName = ValidateStringInput("What is the first name of the student you wish to add?");
            string lastName = ValidateStringInput("What is the last name of the student you wish to add?");
            string email = ValidateStringInput("What is the email of the student you wish to add?");
            string phoneNumber = ValidateStringInput("What is the phone number of the student you wish to add?");
            string personalNumber = ValidateStringInput("What is the personal number of the student you wish to add?");

            //create new student object with the input given by the user
            Student newStudent = new Student
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phoneNumber,
                PersonalNumber = personalNumber
            };

            return newStudent;
        }


        //----------methods for case 4: get staff information----------//

        //method for getting staff information
        public static void GetStaffInformation()
        {
            int userStaffChoice = GetStaffChoice();

            List<Staff> staffMembers = GetStaffMembers(userStaffChoice);

            DisplayStaff(staffMembers);
        }


        //method for getting the user input if they wish to see info from all staff or only from a specific category
        //possible improvement: check if I can change the int to a string in GetStaffChoice and then change the switch case to if/else in GetStaffMembers method
        public static int GetStaffChoice()
        {
            Console.WriteLine(
                    "Which staff members do you wish to see the data of?\n" +
                    "[1] All staff members\n" +
                    "[2] Teachers\n" +
                    "[3] Administrator\n" +
                    "[4] Director");

            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int userChoiceStaff))
                {
                    if (userChoiceStaff >= 1 && userChoiceStaff <= 4)
                    {
                        return userChoiceStaff;
                    }

                    Console.WriteLine("Please enter a number between 1 or 4.");
                }
                else
                {
                    Console.WriteLine("Please enter a number.");
                }
            }
        }


        //method for creating/filtering staff lists
        public static List<Staff> GetStaffMembers(int userStaffChoice)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            switch (userStaffChoice)
            {
                case 1: //all staff members
                    return context.Staff.ToList();

                case 2: //teachers only
                    return context.Staff
                        .Where(staff => staff.Role.Role1 == "Teacher")
                        .ToList();

                case 3: //administrator only
                    return context.Staff
                        .Where(staff => staff.Role.Role1 == "Administrator")
                        .ToList();

                case 4: //director only
                    return context.Staff
                        .Where(staff => staff.Role.Role1 == "Director")
                        .ToList();

                //I need a default value here to ensure every path returns a value,
                //despite never needing the default value since I already check the case numbers in GetStaffChoice()
                default:
                    return new List<Staff>();
            }
        }

        //method to display the staff info
        public static void DisplayStaff(List<Staff> staffMembers)
        {
            Console.Clear();

            foreach (var staff in staffMembers)
            {
                Console.WriteLine($"{staff.FirstName} {staff.LastName}");
            }

            Console.ReadKey();
            Console.Clear();
        }


        //----------methods for case 5: add new staff----------//

        //method for adding new staff member
        public static void AddNewStaff()
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            Staff newStaff = GetStaffInfo();
            context.Staff.Add(newStaff);
            context.SaveChanges();

            Console.WriteLine($"Staff member {newStaff.FirstName} {newStaff.LastName} was successfully added!");

            Console.ReadKey();
            Console.Clear();
        }

        //method for getting info about new staff member to be added
        public static Staff GetStaffInfo()
        {
            //ask user for data about student and validate it via separate ValidateStringInput method
            string firstName = ValidateStringInput("What is the first name of the staff member you wish to add?");
            string lastName = ValidateStringInput("What is the last name of the staff member you wish to add?");

            ShowAllRoles();
            int roleId = ValidateRoleId("What is the roleId of the staff member you wish to add?");

            //create new staff object with the input given by the user
            Staff newStaff = new Staff
            {
                FirstName = firstName,
                LastName = lastName,
                RoleId = roleId
            };

            return newStaff;
        }

        //method for showing all roles
        public static void ShowAllRoles()
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            var roles = context.Roles.ToList(); //show a list of the available roles

            Console.WriteLine("Available roles:");

            foreach (Role role in roles)
            {
                Console.WriteLine($"{role.RoleId}. {role.Role1}");
            }
        }


        //----------methods for case 6: Show how many teachers work per department----------//

        //method to show the amount of teachers per department
        public static void ShowTeachersPerDepartment()
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            Console.Clear();

            var departments = context.Departments.ToList();

            Console.WriteLine("Teachers per department:");

            foreach (var department in departments)
            {
                int teacherCount = context.Staff.Count(staff =>
                    staff.DepartmentId == department.DepartmentId &&
                    staff.RoleId == 1);

                Console.WriteLine($"{department.Department1}: {teacherCount} teachers");
            }

            Console.ReadKey();
            Console.Clear();
        }


        //----------methods for case 7: Show all student information----------//











        //----------methods for validating----------//

        //method for validating string input
        public static string ValidateStringInput(string inputQuestion)
        {
            string userInput = ""; //start with empty user input

            while (string.IsNullOrWhiteSpace(userInput)) //as long as nothing is filled in, keep showing message to write info
            {
                Console.WriteLine(inputQuestion);
                userInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(userInput))
                {
                    Console.WriteLine("Input cannot be empty. Please try again.");
                }
            }

            return userInput; //if something is filled in, return user input
        }


        //method for validating roleId input
        public static int ValidateRoleId(string inputQuestion)
        {
            using var context = new SveaSchoolDBContext(); //connect to database

            while (true)
            {
                Console.WriteLine(inputQuestion);
                string userInput = Console.ReadLine();

                if (int.TryParse(userInput, out int roleId)) //if user input is a number
                {
                    //check if roleId exists in the database
                    bool roleExists = context.Roles
                        .Any(role => role.RoleId == roleId);

                    if (roleExists)
                    {
                        return roleId;
                    }
                }

                Console.WriteLine("Invalid role ID. Please try again.");
            }
        }
    }
}