using System;
using System.Collections.Generic;

namespace QUEUES
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> waitingQueue = new Queue<string>();
            Queue<string> examinationQueue = new Queue<string>();
            string dischargedPatients = "";   
            while (true)
            {
               Console.WriteLine("Options:\n1. Admit new patient\n2. Call patient to examination (Waiting -> Examination)\n3. Discharge patient (Examination -> Discharged)\n4. View all queues\n5. Exit ");
               int user = Convert.ToInt32(Console.ReadLine());
               if (user == 5) break;

                switch (user)
                {
                    case 1:
                        Console.WriteLine("Choose option: 1");
                        Console.WriteLine("Enter patient name:");
                        string Patient = Console.ReadLine();
                        waitingQueue.Enqueue(Patient);
                        Console.WriteLine($"Admitted: {Patient}");
                    break;

                    case 2:
                        Console.WriteLine("Choose option: 2");
                        if (waitingQueue.Count > 0)
                        {
                            string nextPatient = waitingQueue.Dequeue();

                            examinationQueue.Enqueue(nextPatient);
                            Console.WriteLine($"Called to examination: {nextPatient}");
                        }
                        else
                        {
                            Console.WriteLine("No patients in waiting queue.");
                        }
                    break;

                    case 3:
                        Console.WriteLine("Choose option: 3");
                        if (examinationQueue.Count > 0)
                        {
                            string dischargedPatient = examinationQueue.Dequeue();
                            if (dischargedPatients.Length > 0)
                            {
                                dischargedPatients += "\n";
                            }
                            dischargedPatients += dischargedPatient;
                            Console.WriteLine($"Discharged: {dischargedPatient}");
                        }
                        else
                        {
                            Console.WriteLine("No patients in examination queue.");
                        }
                    break;

                    case 4:
                        Console.WriteLine("Choose option: 4");
                        Console.WriteLine("Waiting Room Queue:");
                        foreach (var patient in waitingQueue)
                        {
                            Console.WriteLine("- " + patient);
                        }
                        Console.WriteLine("\nExamination Queue:");
                        foreach (var patient in examinationQueue)
                        {
                            Console.WriteLine("- " + patient);
                        }
                        Console.WriteLine("\nDischarged Patients:");
                        Console.WriteLine("- " + dischargedPatients);
                    break;

                   
                }

            }
        }
    }
}