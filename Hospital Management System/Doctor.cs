using System;
namespace Hospital_Management_System
{
	/// <summary>
	/// Represents a doctor in the system.
	/// </summary>
	public class Doctor : Actor
	{
		/// <summary>
		/// The list of appointments assigned to the doctor.
		/// </summary>
		public List<Appointment> Appointments { get; set; }
		/// <summary>
		/// The list of patients assigned to the doctor.
		/// </summary>
		public List<Actor> Patients { get; set; }

		/// <summary>
		/// Initializes a new instance of the Doctor class with the specified name, email, phone, address and password.
		/// </summary>
		/// <param name="name"></param>
		/// <param name="email"></param>
		/// <param name="phone"></param>
		/// <param name="address"></param>
		/// <param name="password"></param>
		public Doctor(string name, string email, string phone, string address, string password)
		: base(name, email, phone, address, password)
		{
			Appointments = new List<Appointment>();
			Patients = new List<Actor>();
		}

		/// <summary>
		/// Shows the doctor menu.
		/// </summary>
		public override void ShowMenu()
		{
			Utils.ShowConsoleHeader("Doctor");
			Utils.Welcome(Name);
			Console.WriteLine("Please choose an option:");
			Console.WriteLine("1. List doctor details");
			Console.WriteLine("2. List patients");
			Console.WriteLine("3. List appointments");
			Console.WriteLine("4. Check particular patient");
			Console.WriteLine("5. List appointments with patient");
			Console.WriteLine("6. Logout");
			Console.WriteLine("7. Exit");
		}

		/// <summary>
		/// Returns a string representation of the doctor.
		/// </summary>
		/// <returns></returns>
		public override string GetInfo()
		{
			return $"{Name}'s Details\n\nDoctor {base.GetInfo()}";
		}

		/// <summary>
		/// Shows the doctor's info.
		/// </summary>
		public override void ShowInfo()
		{
			Utils.ShowConsoleHeader("Doctor");
			Console.WriteLine(GetInfo());
		}

		/// <summary>
		/// Finds a patient by ID.
		/// </summary>
		public override void FindPatient()
		{
			Utils.ShowConsoleHeader("Check Patient Details");
			int ID = Utils.GetInt("Enter patient ID: ");
			foreach (Actor patient in Patients)
			{
				if (patient.ID == ID)
				{
					Console.WriteLine(patient.GetInfo());
					return;
				}
			}

			Console.WriteLine("Patient not found.");
		}

		/// <summary>
		/// Finds a doctor by ID.
		/// </summary>
		/// <exception cref="NotImplementedException"></exception>
		public override void FindDoctor()
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Shows the patients assigned to the doctor.
		/// </summary>
		public override void ShowPatients()
		{
			Utils.ShowConsoleHeader("My Patients");
			Console.WriteLine($"Patients assigned to {Name}:\n");
			if (Patients.Count == 0)
			{
				Console.WriteLine("You have no patients.");
				return;
			}
			HospitalManagement.ShowActors(Patients);
		}

		/// <summary>
		/// The doctor can't see the list of all doctors.
		/// </summary>
		/// <exception cref="NotImplementedException"></exception>
		public override void ShowDoctors()
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Shows the appointments assigned to the doctor.
		/// </summary>
		public override void ShowAppointments()
		{
			Utils.ShowConsoleHeader("My Appointments");
			Console.WriteLine($"Appointments assigned to {Name}:\n");
			HospitalManagement.ShowAppointments(Appointments);
		}

		/// <summary>
		/// Shows specific appointments with a patient.
		/// </summary>
		public void ShowAppointmentsWithPatient()
		{
			Utils.ShowConsoleHeader("Appointments With");
			int ID = Utils.GetInt("Enter patient ID: ");
			foreach (Actor patient in Patients)
			{
				if (patient.ID == ID)
				{
					patient.ShowAppointments();
					return;
				}
			}

			Console.WriteLine("Patient not found.");
		}

		/// <summary>
		/// Runs the doctor menu.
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
						ShowInfo();
						break;
					case "2":
						ShowPatients();
						break;
					case "3":
						ShowAppointments();
						break;
					case "4":
						FindPatient();
						break;
					case "5":
						ShowAppointmentsWithPatient();
						break;
					case "6":
						Console.WriteLine("Logging out...");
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
		/// Serializes the doctor to a file.
		/// </summary>
		/// <param name="writer"></param>
		public override void Serialize(StreamWriter writer)
		{
			writer.WriteLine($"2\t{Name}\t{Email}\t{Phone}\t{Address}\t{Password}");
		}
	}
}

