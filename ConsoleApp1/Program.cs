using AcademyGroup;
using classPerson;
using StudentClass;
using System;
using static System.Console;
using System.Text;


public class Main_Class
{
    public static void Main()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Academy_Group group = new Academy_Group(10);
            group.AddStudent(new Student("Ivan", "Petrov", 20, "111", 4.5, "A1"));
            group.AddStudent(new Student("Anna", "Ivanova", 19, "222", 3.8, "A2"));
            group.AddStudent(new Student("Oleg", "Sidorov", 21, "333", 4.7, "A1"));


            group.Print();


            foreach (Student temp in group)
                if (temp != null)
                {
                    temp.Print();
                }

            int answer;
            Console.WriteLine();

            do
            {
                WriteLine("1 - Show: ");
                WriteLine("2 - Add student: ");
                WriteLine("3 - Edit student: ");
                WriteLine("4 - Save to file: ");
                WriteLine("5 - Load from file: ");
                WriteLine("6 - Search student: ");
                WriteLine("7 - Remove by surname");
                WriteLine("0 - Exit: ");

                answer = int.Parse(ReadLine());


                switch (answer)
                {
                    case 1:
                        {
                            group.Print();
                            break;
                        }

                    case 2:
                        {
                            Write("Name: ");
                            string name = ReadLine();

                            Write("Surname: ");
                            string surname = ReadLine();

                            Write("Age: ");
                            int age = int.Parse(ReadLine());

                            Write("Phone: ");
                            string phone = ReadLine();

                            Write("GPA: ");
                            double gpa = double.Parse(ReadLine());

                            Write("Group number: ");
                            string groupNum = ReadLine();

                            group.AddStudent(new Student(name, surname, age, phone, gpa, groupNum));
                            break;
                        }
                    case 3:
                        {
                            Write("Name: ");
                            string name = ReadLine();

                            Write("Surname: ");
                            string surname = ReadLine();

                            Write("Age: ");
                            int age = int.Parse(ReadLine());

                            Write("Phone: ");
                            string phone = ReadLine();

                            Write("GPA: ");
                            double gpa = double.Parse(ReadLine());

                            Write("Group number: ");
                            string groupNum = ReadLine();

                            group.EditStudent(new Student(name, surname, age, phone, gpa, groupNum));
                            break;
                        }
                    case 4:
                        {
                            group.Save();
                            WriteLine("Saved");
                            break;
                        }

                    case 5:
                        {
                            group.Load();
                            break;
                        }
                    case 6:
                        {
                            Write("Surname: ");
                            group.SearchStudent(ReadLine());
                            break;
                        }
                    case 7:
                        {
                            Write("Surname to remove: ");
                            string rem = ReadLine();
                            group.RemoveStudent(new Student { Surname = rem });
                            break;
                        }
                }
            } while (answer != 0);


        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }
}



