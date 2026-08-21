namespace Hospital_Management_System;

/// <summary>
/// A receptionist is a person who greets patients and provides them with information and assistance.
/// This mean they can show all patients and doctors and provide statistics information of the hospital.
/// </summary>
public class Receptionist : Actor
{
    /// <summary>
    /// Initializes a new instance of the Receptionist class with the specified name, email, phone, address and password.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="phone"></param>
    /// <param name="address"></param>
    /// <param name="password"></param>
    public Receptionist(string name, string email, string phone, string address, string password)
    : base(name, email, phone, address, password) { }

    /// <summary>
    /// Shows the Receptionist menu.
    /// </summary>
    public override void ShowMenu()
    {
        Utils.ShowConsoleHeader("Receptionist Menu");
        Utils.Welcome(Name);
        Console.WriteLine("Please choose an option:");
        Console.WriteLine("1. List all doctors");
        Console.WriteLine("2. Check doctor details");
        Console.WriteLine("3. List all patients");
        Console.WriteLine("4. Check patient details");
        Console.WriteLine("5. Statistic information");
        Console.WriteLine("6. Go back to login");
        Console.WriteLine("7. Exit");
    }

    /// <summary>
    /// Receptionist doesn't have to show his/her info.
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public override void ShowInfo()
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Finds a patient by ID.
    /// </summary>
    public override void FindPatient()
    {
        Utils.ShowConsoleHeader("Patient Details");
        int ID = Utils.GetInt("Enter patient ID: ");
        Patient? patient = HospitalManagement.GetPatient(ID);

        if (patient != null)
        {
            Console.WriteLine(patient.GetInfo());
        }
        else
        {
            Console.WriteLine("Patient not found.");
        }
    }

    /// <summary>
    /// Finds a doctor by ID.
    /// </summary>
    public override void FindDoctor()
    {
        Utils.ShowConsoleHeader("Doctor Details");

        string input = Utils.GetString("Enter doctor ID or press a key to return to menu: ");
        if (int.TryParse(input, out int ID))
        {

            Doctor? doctor = HospitalManagement.GetDoctor(ID);

            if (doctor != null)
            {
                Console.WriteLine(doctor.GetInfo());
            }
            else
            {
                Console.WriteLine("Doctor not found.");
            }
        }
    }

    /// <summary>
    /// Shows all patients.
    /// </summary>
    public override void ShowPatients()
    {
        Utils.ShowConsoleHeader("All Patients");
        HospitalManagement.ShowPatients();
    }

    /// <summary>
    /// Shows all doctors.
    /// </summary>
    public override void ShowDoctors()
    {
        Utils.ShowConsoleHeader("All Doctors");
        HospitalManagement.ShowDoctors();
    }

    public void ShowStatisticInformation()
    {
        Utils.ShowConsoleHeader("Statistic Information");
        Console.WriteLine($"Total number of patients: {HospitalManagement.GetPatients().Count}");
        Console.WriteLine($"Total number of doctors: {HospitalManagement.GetDoctors().Count}");
        Console.WriteLine($"Total number of appointments: {HospitalManagement.GetAppointments().Count}");
    }

    /// <summary>
    /// Receptionist doesn't have appointments.
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public override void ShowAppointments()
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Main method of the Receptionist.
    /// </summary>
    public override void Run()
    {
        string choice;
        do
        {
            Console.Clear();
            ShowMenu();
            choice = Utils.GetString("Enter your choice: ");
            switch (choice)
            {
                case "1":
                    ShowDoctors();
                    break;
                case "2":
                    FindDoctor();
                    break;
                case "3":
                    ShowPatients();
                    break;
                case "4":
                    FindPatient();
                    break;
                case "5":
                    ShowStatisticInformation();
                    break;
                case "6":
                    Console.WriteLine("Thank you for using the Hospital Management System!");
                    break;
                case "7":
                    Console.WriteLine("Thank you for using the Hospital Management System!");
                    HospitalManagement.SaveData();
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

            Utils.Pause();
        } while (choice != "6" && choice != "7");
    }

    /// <summary>
    /// Serializes the Receptionist to a file.
    /// </summary>
    /// <param name="writer"></param>
    public override void Serialize(StreamWriter writer)
    {
        writer.WriteLine($"4\t{Name}\t{Email}\t{Phone}\t{Address}\t{Password}");
    }
}
