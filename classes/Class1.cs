using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_1._1._4__but_as_classes.classes
{
    //This is for 1.1.4.1
    public class Point
    {
        public double xCoordinate { get; set; }
        public double yCoordinate { get; set; }

        public void ComparePointsX(Point P1, Point P2)
        {
            if (P1.xCoordinate > P2.xCoordinate)
            {
                Console.WriteLine("P1 is to the right of P2");
            }
            else if (P1.xCoordinate == P2.xCoordinate)
            {
                Console.WriteLine("P1 and P2 are on the same axis");
            }
            else
            {
                Console.WriteLine("P1 is to the left of P2");
            }
        }

        public void ComparePointsY(Point P1, Point P2)
        {
            if (P1.yCoordinate > P2.yCoordinate)
            {
                Console.WriteLine("P1 is above of P2");
            }
            else if (P1.xCoordinate == P2.xCoordinate)
            {
                Console.WriteLine("P1 and P2 are on the same axis");
            }
            else
            {
                Console.WriteLine("P1 is below P2");
            }
        }

        public void CompareDistanceBetween(Point P1, Point P2)
        {
            double distanceBetweenX = Math.Abs(P1.xCoordinate - P2.xCoordinate);
            double distanceBetweenY = Math.Abs(P1.yCoordinate - P2.yCoordinate);
            double distanceBetween = Math.Sqrt(Math.Pow(distanceBetweenX, 2) + Math.Pow(distanceBetweenY, 2));
            Console.WriteLine($"The distance between P1 and P2 is {distanceBetween}");
        }
    }




    //this is for 1.1.4.2

    public class Student
    {
        public int StudentId;
        public string StudentFirstName;
        public string StudentLastName;
        public char StudentGrade;
    }

}






