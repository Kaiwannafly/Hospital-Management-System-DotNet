using System;
namespace Hospital_Management_System
{
    /// <summary>
    /// Represents an administrator of the hospital. 
    /// Has the ability to add doctors and patients to the system and view all doctors and patients.
    /// </summary>
    public class Administrator : Actor
    {
        /// <summary>
        /// Initializes a new instance of the Administrator class with the specified name, email, phone, address and password.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="email"></param>
        /// <param name="phone"></param>
        /// <param name="address"></param>
        /// <param name="password"></param>
        public Administrator(string name, string email, string phone, string address, string password)
        : base(name, email, phone, address, password) { }

        /// <summary>
        /// Shows the administrator menu.
        /// </summary>
        public override void ShowMenu()
        {
            Utils.ShowConsoleHeader("Administrator Menu");
            Utils.Welcome(Name);
            Console.WriteLine("Please choose an option:");
            Console.WriteLine("1. List all doctors");
            Console.WriteLine("2. Check doctor details");
            Console.WriteLine("3. List all patients");
            Console.WriteLine("4. Check patient details");
            Console.WriteLine("5. Add doctor");
            Console.WriteLine("6. Add patient");
            Console.WriteLine("7. Logout");
            Console.WriteLine("8. Exit");
        }

        /// <summary>
        /// Admin doesn't have to show his/her info.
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

        // Prompt the user for information and create an Actor object.
        public Actor CreateActor(string role){
            string firstName = Utils.GetString("First name: ");
            string lastName = Utils.GetString("Last name: ");
            string name = firstName + " " + lastName;
            string email = Utils.GetEmail("Email: ");
            string phone = Utils.GetString("Phone: ");
            string streetNumber = Utils.GetString("Street number: ");
            string street = Utils.GetString("Street: ");
            string city = Utils.GetString("City: ");
            string state = Utils.GetString("State: ");
            string address = streetNumber + " " + street + ", " + city + ", " + state;
            string password = Utils.GetPassword("Password: ");

            // Send a confirmation email to the user.
            Utils.SendEmail(email, "Welcome to the Hospital Management System!", $"Dear {name},\n\nYou have been registered to the Hospital Management System as a {role}.\n\nYour login details are:\nEmail: {email}\nPassword: {password}\n\nPlease keep this email for your records.\n\nThank you,\nHospital Management System");

            return ActorFactory.CreateActor(name, email, phone, address, password, role);
        }

        /// <summary>
        /// Adds a doctor to the system.
        /// </summary>
        public void AddDoctor()
        {
            Utils.ShowConsoleHeader("Add Doctor");
            Doctor doctor = (Doctor)CreateActor("Doctor");
            HospitalManagement.AddActor(doctor);
            Console.WriteLine($"{doctor.Name} added to the system!");
        }   

        /// <summary>
        /// Adds a patient to the system.
        /// </summary>
        public void AddPatient()
        {
            Utils.ShowConsoleHeader("Add Patient");
            Patient patient = (Patient)CreateActor("Patient");
            HospitalManagement.AddActor(patient);
            Console.WriteLine($"{patient.Name} added to the system!");
        }

        /// <summary>
        /// Admin doesn't have appointments.
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public override void ShowAppointments()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Main method of the administrator.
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
                        AddDoctor();
                        break;
                    case "6":
                        AddPatient();
                        break;
                    case "7":
                        Console.WriteLine("Thank you for using the Hospital Management System!");
                        break;
                    case "8":
                        Console.WriteLine("Thank you for using the Hospital Management System!");
                        HospitalManagement.SaveData();
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Utils.Pause();
            } while (choice != "7" && choice != "8");
        }

        /// <summary>
        /// Serializes the administrator to a file.
        /// </summary>
        /// <param name="writer"></param>
        public override void Serialize(StreamWriter writer)
        {
            writer.WriteLine($"3\t{Name}\t{Email}\t{Phone}\t{Address}\t{Password}");
        }
    }
}

