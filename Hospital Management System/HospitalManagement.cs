namespace Hospital_Management_System;
using System.Collections.Generic;
using System.IO.Compression;

/// <summary>
/// Represents the hospital management system.
/// </summary>
public class HospitalManagement
{
    /// <summary>
    /// The list of actors in the system.
    /// </summary>
    public static List<Actor> actors = new List<Actor>();
    /// <summary>
    /// The currently logged in actor.
    /// </summary>
    public static Actor? loggedInActor;
    public static Actor? receptionist;
    /// <summary>
    /// The instance of the DataFactory class.
    /// </summary>
    public static DataFactory dataFactory = DataFactory.Instance;

    /// <summary>
    /// Loads the data from the files.
    /// </summary>
    public static void LoadData()
    {
        // Load the actors from the file.
        actors = dataFactory.LoadActors();
        // Find the receptionist and assign it to the receptionist variable.
        receptionist = actors.Find(actor => actor is Receptionist);
        // If there is no receptionist, create a new one.
        receptionist ??= new Receptionist("Receptionist", "receptionist@gmail.com", "1234567890", "123 Main St, Toronto, ON", "1");
        // Load the appointments from the file.
        dataFactory.LoadAppointments(actors);
    }

    /// <summary>
    /// Gets all appointments.
    /// </summary>
    /// <returns></returns>
    public static List<Appointment> GetAppointments()
    {
        List<Appointment> appointments = new List<Appointment>();
        foreach (Actor actor in actors)
        {
            if (actor is Doctor doctor)
            {
                appointments.AddRange(doctor.Appointments);
            }
        }
        return appointments;
    }

    /// <summary>
    /// Saves the data to the files.
    /// </summary>
    public static void SaveData()
    {
        dataFactory.SaveActors(actors);
        dataFactory.SaveAppointments(GetAppointments());
    }

    /// <summary>
    /// Shows the welcome menu.
    /// </summary>
    public static void ShowMenu()
    {
        Utils.ShowConsoleHeader("Welcome Menu");
        Console.WriteLine("Please choose an option:");
        Console.WriteLine("1. Login");
        Console.WriteLine("2. Meet the receptionist");
        Console.WriteLine("3. Exit");
    }

    /// <summary>
    /// Runs the hospital management system.
    /// </summary>
    public static void Run()
    {
        LoadData();
        string choice;
        do
        {
            Console.Clear();
            ShowMenu();
            choice = Utils.GetString("Enter your choice: ");
            switch (choice)
            {
                case "1":
                    Login();
                    break;
                case "2":
                    receptionist!.Run();
                    break;
                case "3":
                    Console.WriteLine("Thank you for using the Hospital Management System!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    Utils.Pause();
                    break;
            }
            loggedInActor = null;
        } while (choice != "3");

        SaveData();
    }

    /// <summary>
    /// Adds an actor to the system.
    /// </summary>
    /// <param name="actor"></param>
    public static void AddActor(Actor actor)
    {
        actors.Add(actor);
    }

    /// <summary>
    /// Logs in an actor.
    /// </summary>
    public static void Login()
    {
        Console.Clear();
        Utils.ShowConsoleHeader("Login");
        int ID = Utils.GetInt("Enter your ID: ");
        string password = Utils.GetPassword("Enter your password: ");

        if (Login(ID, password))
        {
            Console.WriteLine("Login successful!");
        }
        else
        {
            Console.WriteLine("Login failed. Please try again.");
        }

        Utils.Pause();
        loggedInActor?.Run();
    }

    /// <summary>
    /// Validates the ID and password and logs in the actor.
    /// </summary>
    /// <param name="ID"></param>
    /// <param name="password"></param>
    /// <returns></returns>
    private static bool Login(int ID, string password)
    {
        foreach (Actor actor in actors)
        {
            if (actor.ID == ID && actor.Password == password)
            {
                loggedInActor = actor;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="actors"></param>
    public static void ShowActors<T>(List<T> actors)
    {
        Console.WriteLine(Utils.DashLine(111));
        Console.WriteLine($"| {"ID",-10}| {"Name",-15}| {"Email",-25}| {"Phone",-15}| {"Address",-35}|");
        Console.WriteLine(Utils.DashLine(111));
        foreach (T actor in actors)
        {
            Console.WriteLine(actor);
            Console.WriteLine(Utils.DashLine(111));
        }

        Console.WriteLine();
    }

    /// <summary>
    /// Finds an actor by ID.
    /// </summary>
    /// <returns></returns>
    public static List<Actor> GetDoctors()
    {
        List<Actor> doctors = new List<Actor>();
        foreach (Actor actor in actors)
        {
            if (actor is Doctor)
            {
                doctors.Add(actor);
            }
        }

        return doctors;
    }

    /// <summary>
    /// Shows all doctors.
    /// </summary>
    public static void ShowDoctors()
    {
        List<Actor> doctors = GetDoctors();
        if (doctors.Count == 0)
        {
            Console.WriteLine("There are no doctors.");
            return;
        }
        ShowActors(doctors);
    }

    /// <summary>
    /// Shows all appointments.
    /// </summary>
    /// <param name="appointments"></param>
    public static void ShowAppointments(List<Appointment> appointments)
    {

        if (appointments.Count == 0)
        {
            Console.WriteLine("You have no appointments.");
            return;
        }

        Console.WriteLine(Utils.DashLine(62));
        Console.WriteLine($"| {"Doctor",-15}| {"Patient",-15}| {"Description",-25}|");
        Console.WriteLine(Utils.DashLine(62));
        foreach (Appointment appointment in appointments)
        {
            Console.WriteLine(appointment);
            Console.WriteLine(Utils.DashLine(62));
        }

        Console.WriteLine();
    }

    /// <summary>
    /// Finds a doctor by ID.
    /// </summary>
    /// <param name="ID"></param>
    /// <returns></returns>
    public static Doctor? GetDoctor(int ID)
    {
        foreach (Actor actor in actors)
        {
            if (actor is Doctor doctor && doctor.ID == ID)
            {
                return doctor;
            }
        }

        return null;
    }

    /// <summary>
    /// Finds a patient by ID.
    /// </summary>
    /// <param name="ID"></param>
    /// <returns></returns>
    public static Patient? GetPatient(int ID)
    {
        foreach (Actor actor in actors)
        {
            if (actor is Patient patient && patient.ID == ID)
            {
                return patient;
            }
        }

        return null;
    }

    /// <summary>
    /// Finds a patient by name.
    /// </summary>
    /// <returns></returns>
    public static List<Actor> GetPatients()
    {
        List<Actor> patients = new List<Actor>();
        foreach (Actor actor in actors)
        {
            if (actor is Patient)
            {
                patients.Add(actor);
            }
        }

        return patients;
    }

    /// <summary>
    /// Shows all patients.
    /// </summary>
    public static void ShowPatients()
    {
        List<Actor> patients = GetPatients();
        if (patients.Count == 0)
        {
            Console.WriteLine("There are no patients.");
            return;
        }
        ShowActors(patients);
    }

    /// <summary>
    /// Books an appointment.
    /// </summary>
    /// <param name="doctor"></param>
    /// <param name="patient"></param>
    /// <param name="description"></param>
    public static void BookAppointment(Doctor doctor, Patient patient, string description)
    {
        // Add the appointment to the doctor and patient.
        doctor.Appointments.Add(new Appointment(doctor, patient, description));
        patient.Appointments.Add(new Appointment(doctor, patient, description));
    }
}
