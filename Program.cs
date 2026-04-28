using System;
using System.Collections.Generic;
using System.Numerics;

namespace HMS_OOP_version
{
    internal class Program
    {
        static List<Patient> patients = new List<Patient>();
        static List<Doctors> doctors = new List<Doctors>();

        // ================= SEED DATA =================
        static void SeedData()
        {
            patients.Add(new Patient("Ali", "Flu", "General", "A+"));
            patients.Add(new Patient("Sara", "Fracture", "Ortho", "O-"));

            doctors.Add(new Doctors("Dr. Noor", 5));
        }

        // ================= MENU =================
        static void DisplayMenu()
        {
            Console.WriteLine("===== HMS SYSTEM =====");
            Console.WriteLine("1. Register Patient");
            Console.WriteLine("2. Admit Patient");
            Console.WriteLine("3. Discharge Patient");
            Console.WriteLine("4. Search Patient");
            Console.WriteLine("5. List Admitted Patients");
            Console.WriteLine("6. Transfer Patient Doctor");
            Console.WriteLine("7. Billing Report");
            Console.WriteLine("8. Add Doctor");
            Console.WriteLine("9. Doctor Salary Report");
            Console.WriteLine("10. Exit");
        }

        // ================= REGISTER =================
        static void RegisterPatient()
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Diagnosis: ");
            string diagnosis = Console.ReadLine();

            Console.Write("Department: ");
            string department = Console.ReadLine();

            Console.Write("Blood Type: ");
            string blood = Console.ReadLine();

            patients.Add(new Patient(name, diagnosis, department, blood));
        }

        // ================= SEARCH =================
        static Patient SearchPatient(string name)
        {
            foreach (var p in patients)
            {
                if (p.Name.ToLower() == name.ToLower() || p.Id.ToLower() == name.ToLower())
                    return p;
            }
            return null;
        }


        public static void PrintPatientInformation(Patient p)
        {
            p.PrintInformation();
            // patients[0].PrintInformation();
        }


        // ================= ADMIT =================
        static void AdmitPatient()
        {
            Console.Write("Patient name: ");
            string name = Console.ReadLine();

            Patient p = SearchPatient(name);

            if (p == null)
            {
                Console.WriteLine("Not found");
                return;
            }

            Console.Write("Doctor name: ");
            string doc = Console.ReadLine();

            p.Admit(doc);
            Console.WriteLine("Admitted successfully");
        }

        // ================= DISCHARGE =================
        static void DischargePatient()
        {
            Console.Write("Patient name: ");
            string name = Console.ReadLine();

            Patient p = SearchPatient(name);

            if (p == null)
            {
                Console.WriteLine("Not found");
                return;
            }

            p.Discharge();
            Console.WriteLine("Discharged successfully");
        }

        // ================= LIST =================
        static void ListAdmittedPatients()
        {
            bool found = false;

            foreach (var p in patients)
            {
                if (p.IsAdmitted)
                {
                    Console.WriteLine(p.Id + " | " + p.Name + " | " + p.AssignedDoctor);
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("No admitted patients");
        }

        // ================= BILLING =================
        static void BillingReport()
        {
            double total = 0;
            double min = double.MaxValue;
            double max = 0;

            foreach (var p in patients)
            {
                total += p.BillingAmount;

                if (p.BillingAmount < min)
                    min = p.BillingAmount;

                if (p.BillingAmount > max)
                    max = p.BillingAmount;
            }

            Console.WriteLine("Total: " + total);
            Console.WriteLine("Min: " + min);
            Console.WriteLine("Max: " + max);
        }

        // ================= ADD DOCTOR =================
        static void AddDoctor()
        {
            Console.Write("Doctor name: ");
            string name = Console.ReadLine();

            Console.Write("Slots: ");
            int slots = int.Parse(Console.ReadLine());

            doctors.Add(new Doctor(name, slots));
        }

        // ================= DOCTOR REPORT =================
        static void DoctorSalaryReport()
        {
            foreach (var d in doctors)
            {
                double salary = 300 + (d.VisitCount * 15);
                Console.WriteLine(d.Name + " | Salary: " + salary);
            }
        }

        // ================= EXIT =================
        static bool ExitSystem()
        {
            Console.Write("Exit? (true/false): ");
            string input = Console.ReadLine();

            return input.ToLower() == "true";
        }

        // ================= MAIN =================
        static void Main(string[] args)
        {
            SeedData();

            bool exit = false;

            while (!exit)
            {
                DisplayMenu();

                Console.Write("Choose: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1: RegisterPatient(); break;
                    case 2: AdmitPatient(); break;
                    case 3: DischargePatient(); break;

                    case 4:
                        Console.Write("Search: ");
                        var p = SearchPatient(Console.ReadLine());
                        Console.WriteLine(p != null ? p.Name : "Not found");
                        break;

                    case 5:
                        ListAdmittedPatients();
                        break;


                    case 6:
                        Console.WriteLine("Simple transfer not implemented");
                        break;

                    case 7:
                        BillingReport();
                        break;

                    case 8: AddDoctor(); break;
                    case 9: DoctorSalaryReport(); break;

                    case 10:
                        exit = ExitSystem();
                        break;

                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }

                Console.WriteLine("\nPress key...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    // ================= PATIENT =================
    class Patient
    {
        public string Id;
        public string Name;
        public string Diagnosis;
        public string Department;
        public string BloodType;

        public bool IsAdmitted;
        public string AssignedDoctor;
        public double BillingAmount;

        private static int counter = 1;

        public Patient(string name, string diagnosis, string dept, string blood)
        {
            Id = "P" + counter.ToString("D3");
            counter++;

            Name = name;
            Diagnosis = diagnosis;
            Department = dept;
            BloodType = blood;

            IsAdmitted = false;
            AssignedDoctor = "";
            BillingAmount = 0;
        }

        public void Admit(string doctor)
        {
            IsAdmitted = true;
            AssignedDoctor = doctor;
        }

        public void Discharge()
        {
            IsAdmitted = false;
            AssignedDoctor = "";
        }


        public void PrintInformation()
        {

            Console.WriteLine("Name :" + Name);

            Console.WriteLine("Id :" + Id);

            Console.WriteLine("diagnose :" + Diagnosis);

            Console.WriteLine("department :" + Department);

            Console.WriteLine("assigned Doctor :" + AssignedDoctor);

        }




    // ================= DOCTOR =================
    class Doctor
        {
            public string Name;
            public int Slots;
            public int VisitCount;

            public Doctor(string name, int slots)
            {
                Name = name;
                Slots = slots;
                VisitCount = 0;
            }
        }
    }
}