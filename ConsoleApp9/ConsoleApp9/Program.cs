using System.Threading.Channels;

namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region if else
            //Console.WriteLine("Please insert the password");
            //string password;
            //password = Console.ReadLine();
            //if (password == "abcd")
            //{
            //    Console.WriteLine("The password is valid");
            //}
            //else
            //{
            //    Console.WriteLine("password is not valid, try again");
            //}
            #endregion
            #region second task
            //string city, country;
            //Console.WriteLine("Please write the name of city: ");
            //city=Console.ReadLine();
            //Console.WriteLine("Please write here country's name: ");
            //country=Console.ReadLine();
            //if (city=="Baku" & country == "Azerbaijan")
            //{
            //    Console.WriteLine("Information is correct");
            //}
            //else
            //{
            //    Console.WriteLine("Wrong information!!!!!");
            //}
            #endregion
            #region task3
            //int exam1, exam2, exam3, avarage;
            //string result="hata!";
            //Console.WriteLine("Enter first exam's mark");
            //exam1=int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter second exam's mark");
            //exam2=int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter last exam's mark");
            //exam3=int.Parse(Console.ReadLine());

            //avarage = (exam1 + exam2 + exam3)/3;
            //Console.WriteLine("Avarage mark is: "+avarage);
            //if(avarage>0  & avarage<=50)
            //{
            //    result= "You have passed the exam";
            //}
            //if (avarage > 50 & avarage <= 90)
            //{
            //    result = "Thas's great result";
            //}
            //if (avarage > 90 & avarage <= 100)
            //{
            //    result = "Thas's brilliant mark";
            //}
            //Console.WriteLine(result);

            //int exam1, exam2, exam3, avarage;
            //string result="Eror";
            //Console.WriteLine("Please enter the first result of your exam");
            //exam1=int.Parse(Console.ReadLine());
            //Console.WriteLine("Please enter the second result of your exam");
            //exam2 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Please enter the last result of your exam");
            //exam3 = int.Parse(Console.ReadLine());

            //avarage = (exam1 + exam2 + exam3) / 3;
            //Console.WriteLine("This is your avarage result: " + avarage);
            //if(avarage>0 & avarage <= 50)
            //{
            //    result = "You've passed the exam";
            //}
            //if (avarage > 50 & avarage <= 70)
            //{
            //    result = "Thats cool mark";
            //}
            //if (avarage > 70 & avarage <= 100)
            //{
            //    result = "You're the brilliant";
            //}
            //Console.WriteLine(result);
            #endregion
            #region task4
            //string city;
            //Console.WriteLine("Please enter the name of city");
            //city=Console.ReadLine();
            //if(city=="ankara"||city=="baku"||city=="trabzon")
            //{
            //    Console.WriteLine("that's the correct city");
            //}
            //else
            //{
            //    Console.WriteLine("totally wrong city");
            //}
            //Console.WriteLine("Please add the username");          
            //string userName=Console.ReadLine();
            //if (userName!="admin")
            //{
            //    Console.WriteLine("This is not username:");
            //}
            //else
            //{
            //    Console.WriteLine("This is the username");
            //}
            //int number;
            //number = 30;
            //int result = number % 5;
            //Console.WriteLine(result);
            //Console.WriteLine("Please enter the first number");
            //int number1=int.Parse(Console.ReadLine());
            //Console.WriteLine("Please enter second number");
            //int number2=int.Parse(Console.ReadLine());
            //int result = number1 % number2;
            //Console.WriteLine("Thats our final result: "+ result);
            //int number;
            //number=int.Parse(Console.ReadLine());
            //if (number % 2 == 0)
            //{
            //    Console.WriteLine("bu cut regemdir");
            //}
            //else
            //    Console.WriteLine("bu tek reqemdir");
            //int number = 20;
            //Console.WriteLine(number);
            //if (number %2==0)
            //{
            //    Console.WriteLine("EDED CUTDUR");
            //}
            //else
            //{
            //    Console.WriteLine("eded tekdir");
            //}
            #endregion
            #region Task5
            //char team;
            //team=char.Parse(Console.ReadLine()) ;
            //if(team =='b' | team == 'B')
            //{
            //    Console.WriteLine("Besiktas");
            //}
            //if(team =='f'| team == 'F')
            //{
            //    Console.WriteLine("Fenerbahce");
            //}
            //if( team =='g'| team == 'G')
            //{
            //    Console.WriteLine("Galatasaray");
            //}

            #endregion
            #region Switch Case
            //            Console.WriteLine("Please enter the number of month: ");
            //            int  monthNumber;
            //            monthNumber=int.Parse(Console.ReadLine());
            //            switch (monthNumber)
            //            {
            //                case 1:Console.WriteLine("Yanvar");
            //                    break;
            //                case 2:
            //                    Console.WriteLine("Fevral");
            //                    break;
            //                case 3:
            //                    Console.WriteLine("Mart");
            //                    break;
            //                case 4:
            //                    Console.WriteLine("Aprel");
            //                    break;
            //                case 5:
            //                    Console.WriteLine("May");
            //                    break;
            //                case 6:
            //                    Console.WriteLine("Iyun");
            //                    break;
            //                case 7:
            //                    Console.WriteLine("Iyul");
            //                    break;
            //                case 8:
            //                    Console.WriteLine("Avgust");
            //                    break;
            //                case 9:
            //                    Console.WriteLine("September");
            //                    break;
            //                case 10:
            //                    Console.WriteLine("October");
            //                    break;
            //                case 11:
            //                    Console.WriteLine("Novomber");
            //                    break;
            //                case 12:
            //                    Console.WriteLine("December");
            //                    break;
            //                default:
            //                    break;

            //}



            //Console.WriteLine("Please enter the month number");
            //int monthNumber;
            //monthNumber=int.Parse(Console.ReadLine());
            //switch (monthNumber)
            //{
            //    case 1: Console.WriteLine("Yanvar"); break;
            //    case 2: Console.WriteLine("Fevral"); break;
            //    case 3: Console.WriteLine("Mart"); break;
            //    case 4: Console.WriteLine("Aprel"); break;
            //    case 5: Console.WriteLine("May"); break;
            //    case 6: Console.WriteLine("Iyun"); break;
            //    case 7: Console.WriteLine("Iyul"); break;
            //    case 8: Console.WriteLine("Avgust"); break;
            //    case 9: Console.WriteLine("September"); break;
            //    case 10: Console.WriteLine("Novomber"); break;
            //    case 11: Console.WriteLine("October"); break;
            //    case 12: Console.WriteLine("Deecember"); break;
            //    default:
            //        break;
            //}

            //int number1, number2, result;
            //char symbol;
            //Console.WriteLine("Please enter the first number: ");
            //number1=int.Parse(Console.ReadLine());
            //Console.WriteLine("Please enter second number: ");
            //number2=int.Parse(Console.ReadLine());
            //Console.WriteLine("Please enter the symbol: ");
            //symbol=char.Parse(Console.ReadLine());
            //switch(symbol)
            //{
            //    case '+':
            //        result=number1 + number2;
            //        Console.WriteLine("Cem "+ result);
            //        break;
            //    case '-':
            //        result = number1 - number2;
            //        Console.WriteLine("Ferq " + result);
            //        break;
            //    case '*':
            //        result = number1 * number2;
            //        Console.WriteLine("Vurma " + result);
            //        break;
            //    case '/':
            //        result = number1 / number2;
            //        Console.WriteLine("Bolme " + result);
            //        break;
            //        default:
            //        Console.WriteLine("Symbol is not valid");
            //        break;

            //}

            #endregion
            //int result, dayNumber;
            //Console.WriteLine("Gun secin");
            //dayNumber = int.Parse(Console.ReadLine());
            //switch(dayNumber)
            //{
            //    case 1: Console.WriteLine("1.ci gun");break;
            //    case 2: Console.WriteLine("2.ci gun"); break;
            //    case 3: Console.WriteLine("3.ci gun"); break;
            //    case 4: Console.WriteLine("4.ci gun"); break;
            //    case 5: Console.WriteLine("5.ci gun"); break;
            //    case 6: Console.WriteLine("6.ci gun"); break;
            //    case 7: Console.WriteLine("7.ci gun"); break;
            //    default:
            //        Console.WriteLine("Duzgun gun deyil");
            //        break;
            //}
        }
    }
}
