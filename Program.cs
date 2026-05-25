using System.Numerics;

class Person
{
    public static void Main(string[] args)
    {
        // ✅ Validate number of students
        int no_stud;
        while (true)
        {
            Console.WriteLine("Enter the number of students :");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out no_stud) || no_stud <= 0)
            {
                Console.WriteLine("Invalid input. Enter a valid correct number.");
                continue;
            }
            break;
        }

        // ✅ Validate number of subjects
        int no_sub;
        while (true)
        {
            Console.WriteLine("Enter the number of Subject :");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out no_sub) || no_sub <= 0)
            {
                Console.WriteLine("Invalid input. Enter a valid correct number.");
                continue;
            }
            break;
        }

        List<String> sub_List = new List<String>();

        // ✅ Validate subject names
        for (int q = 0; q < no_sub; q++)
        {
            while (true)
            {
                Console.WriteLine("Enter the subject " + q + " name : ");
                string? subInput = Console.ReadLine();

                int temp;

                if (string.IsNullOrWhiteSpace(subInput) || int.TryParse(subInput, out temp))
                {
                    Console.WriteLine("Invalid subject name!");
                    continue;
                }

                sub_List.Add(subInput);
                break;
            }
        }

        Dictionary<int, List<int>> studentGrades = new Dictionary<int, List<int>>();

        // ✅ Validate marks input
        for (int i = 0; i < no_stud; i++)
        {
            Console.WriteLine("Enter the Student " + i + " marks : ");
            List<int> sing_std_mark = new List<int>();

            for (int j = 0; j < no_sub; j++)
            {
                int sub_mark;

                while (true)
                {
                    Console.WriteLine("enter the mark for the subject " + sub_List[j] + " :");
                    string? input = Console.ReadLine();

                    if (!int.TryParse(input, out sub_mark))
                    {
                        Console.WriteLine("Invalid input. Enter a number.");
                        continue;
                    }

                    if (sub_mark < 0 || sub_mark > 100)
                    {
                        Console.WriteLine("Marks must be between 0 and 100.");
                        continue;
                    }

                    break;
                }

                sing_std_mark.Add(sub_mark);
            }

            studentGrades.Add(i, sing_std_mark);
        }

        grad_calc(no_stud, no_sub, studentGrades, sub_List);
    }

    public static void grad_calc<T>(T no_stud, T no_sub,
        IEnumerable<KeyValuePair<T, List<T>>> studentGrades,
        List<String> sub_List)
    {
        Dictionary<T, List<T>> gradDict = studentGrades.ToDictionary(x => x.Key, x => x.Value);
        List<List<T>> all_std_mark = new List<List<T>>();

        foreach (T ite in gradDict.Keys)
        {
            List<T> std_marks = new List<T>();
            std_marks.AddRange(gradDict[ite]);

            Console.WriteLine("The Grade of student " + ite);

            foreach (T i in std_marks)
            {
                int j = Convert.ToInt32(i);

                if (j > 90) Console.WriteLine("Grade for the mark " + j + "in subject " + sub_List[Convert.ToInt32(ite)] + " is : A ");
                else if (j > 80) Console.WriteLine("Grade for the mark " + j + " in subject " + sub_List[Convert.ToInt32(ite)] + " is : B ");
                else if (j > 70) Console.WriteLine("Grade for the mark " + j + " in subject " + sub_List[Convert.ToInt32(ite)] + " is : C ");
                else if (j > 60) Console.WriteLine("Grade for the mark " + j + " in subject " + sub_List[Convert.ToInt32(ite)] + " is : D ");
                else Console.WriteLine("Grade for the mark " + j + " in subject " + sub_List[Convert.ToInt32(ite)] + " is : E ");
            }

            Console.WriteLine("The Average mark for the student " + ite + " is " +
                (int)std_marks.Cast<int>().Average());

            all_std_mark.Add(std_marks);
        }

        for (int i = 0; i < Convert.ToInt32(no_sub); i++)
        {
            int sub_one_tot = 0;

            for (int j = 0; j < Convert.ToInt32(no_stud); j++)
            {
                sub_one_tot += Convert.ToInt32(all_std_mark[j][i]);
            }

            Console.WriteLine("The average mark for the subject " +
                sub_List[i] + " is " + sub_one_tot / Convert.ToInt32(no_stud));
        }
    }
}
