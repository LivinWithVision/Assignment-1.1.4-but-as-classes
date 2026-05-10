using System;
using Assignment_1._1._4__but_as_classes.classes;


//Here we go, let's try this fancy stuuff

Point P1 = new Point();
Point P2 = new Point();

P1.xCoordinate = 8;
P1.yCoordinate = 12;

P2.xCoordinate = 2;
P2.yCoordinate = 15;

P1.ComparePointsX(P1, P2);
P1.ComparePointsY(P1, P2);
P1.CompareDistanceBetween(P1, P2);

//class Program
//{
//    static void Main(string[] args)
//    {
//        // declare P1
//        Point P1 = new Point();


//        //declare P1's data
//        P1.xCoordinate = 10;
//        P1.yCoordinate = 10;


//        //declare P2
//        Point P2 = new Point();


//        //declare P2's data
//        P2.xCoordinate = 10;
//        P2.yCoordinate = 10;

//        //Display the values of P1 and P2 on the console
//        Console.WriteLine($"P1: X = {P1.xCoordinate}, Y = {P1.yCoordinate}");
//        Console.WriteLine($"P2: X = {P2.xCoordinate}, Y = {P2.yCoordinate}");

//        if (P1.xCoordinate > P2.xCoordinate)
//        {
//            Console.WriteLine("P2 is to the left of P1");
//        }
//        else if (P1.xCoordinate == P2.xCoordinate)
//        {
//            Console.WriteLine("P1 and P2 are on the same axis");
//        }
//        else
//        {
//            Console.WriteLine("P2 is to the right of P1");
//        }
//    }
//}


Student studentOne = new Student();
{
    studentOne.StudentId = 1;
    studentOne.StudentFirstName = "John";
    studentOne.StudentLastName = "Doe";
    studentOne.StudentGrade = 'A';
}

////var studentOne = new Student
////{
////    StudentId = 1,
////    StudentFirstName = "John",
////    StudentLastName = "Doe",
////    StudentGrade = 'A'
////};


Console.WriteLine($"studentOne: {studentOne.StudentId}, {studentOne.StudentFirstName}, {studentOne.StudentLastName}, {studentOne.StudentGrade}");
