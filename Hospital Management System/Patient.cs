using System;
using System.ComponentModel;
namespace Hospital_Management_System
{
	/// <summary>
	/// Represents a patient.
	/// </summary>
	public class Patient : Actor
	{
		/// <summary>
		/// The doctor of the patient.
		/// </summary>
		public Doctor? Doctor { get; set; }
		/// <summary>
		/// The appointments of the patient.
		/// </summary>
		public List<Appointment> Appointments { get; set; }

		/// <summary>
		/// Initializes a new instance of the Patient class with the specified name, email, phone, address and password.
		/// </summary>
		/// <param name="name"></param>
		/// <param name="email"></param>
		/// <param name="phone"></param>
		/// <param name="address"></param>
		/// <param name="password"></param>
		public Patient(string name, string email, string phone, string address, string password)
		: base(name, email, phone, address, password)
		{
			Appointments = new List<Appointment>();
		}

		/// <summary>
		/// Shows the patient menu.
		/// </summary>
		public override void ShowMenu()
		{
			Utils.ShowConsoleHeader("Patient");
			Utils.Welcome(Name);
			Console.WriteLine("Please choose an option:");
			Console.WriteLine("1. List patient details");
			Console.WriteLine("2. List my doctor details");
			Console.WriteLine("3. List all appointments");
			Console.WriteLine("4. Book appointment");
			Console.WriteLine("5. Exit to login");
			Console.WriteLine("6. Exit System");
		}

		/// <summary>
		/// Returns a string representation of the patient.
		/// </summary>
		/// <returns></returns>
		public override string GetInfo()
		{
			return $"{Name}'s Details\n\nPatient {base.GetInfo()}";
		}

		/// <summary>
		/// Shows the patient's info.
		/// </summary>
		public override void ShowInfo()
		{
			Utils.ShowConsoleHeader("Patient");
			Console.WriteLine(GetInfo());
		}

		/// <summary>
		/// A patient can't find another patient.
		/// </summary>
		/// <exception cref="NotImplementedException"></exception>
		public override void FindPatient()
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Finds a doctor by ID.
		/// </summary>
		public override void FindDoctor()
		{
			Console.WriteLine("You are not registered to a doctor. Please choose which doctor you would like to register with:");
			HospitalManagement.ShowDoctors();
			int doctorID = Utils.GetInt("Please choose a doctor: ");

			// Find the doctor.
			Doctor = HospitalManagement.GetDoctor(doctorID);

			// If the doctor is found, register the patient to the doctor.
			if (HasDoctor())
			{
				Doctor!.Patients.Add(this);
				Console.WriteLine("You have been registered to a doctor successfully.");
			}
			else
			{
				Console.WriteLine("Invalid doctor ID. Please try again.");
			}
		}

		/// <summary>
		/// A patient can't see all patients.
		/// </summary>
		/// <exception cref="NotImplementedException"></exception>
		public override void ShowPatients()
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Shows doctorsassigned to the patient.
		/// </summary>
		public override void ShowDoctors()
		{
			Utils.ShowConsoleHeader("My Doctor");
			if (!HasDoctor())
			{
				Console.WriteLine("You are not registered to a doctor.");
			}
			else
			{
				Console.WriteLine("Your doctor:\n");
				Console.WriteLine(Doctor!.GetInfo());
			}
		}

		/// <summary>
		/// Shows the appointments of the patient.
		/// </summary>
		public override void ShowAppointments()
		{
			HospitalManagement.ShowAppointments(Appointments);
		}

		/// <summary>
		/// Shows the appointments of the patient with the doctors.
		/// </summary>
		public void ShowAppointmentWithDoctors()
		{
			Utils.ShowConsoleHeader("My Appointments");
			Console.WriteLine($"Appointments for {Name}\n");
			ShowAppointments();
		}

		/// <summary>
		/// Checks if the patient has a doctor.
		/// </summary>
		/// <returns></returns>
		private Boolean HasDoctor()
		{
			return Doctor != null;
		}

		/// <summary>
		/// Books an appointment with the doctor.
		/// </summary>
		public void BookAppointment() 
		{
			Utils.ShowConsoleHeader("Book Appointment"); 
			// If the patient doesn't have a doctor, find a doctor.
			if (!HasDoctor())
			{
				FindDoctor();
			}

			// If the patient has a doctor, book an appointment.
			if (HasDoctor())
			{
				Console.WriteLine($"You are booking an appointment with {Doctor?.Name}.");
				string description = Utils.GetString("Description of the appointment: ");
				HospitalManagement.BookAppointment(Doctor!, this, description);
				Utils.SendEmail(Doctor!.Email, $"Appointment with {Name}", $"Dear {Doctor!.Name},\n\nYou have an appointment with {Name}, description: {description}.\n\nRegards,\nHospital Management System"); //send email to doctor 
				Utils.SendEmail(Email, $"Appointment with {Doctor!.Name}", $"Dear {Name},\n\nYou have an appointment with {Doctor!.Name}, description: {description}.\n\nRegards,\nHospital Management System"); // send email to patient
				Console.WriteLine("The appointment has been booked successfully.");
			}
		}

		/// <summary>
		/// Runs the patient menu.
		/// </summary>
		public override void Run()
		{
			string choice;
			do
			{
				Console.Clear();
				ShowMenu();
				choice = Utils.GetString("Please enter your choice: ");
				switch (choice)
				{
					case "1":
						ShowInfo();
						break;
					case "2":
						ShowDoctors();
						break;
					case "3":
						ShowAppointmentWithDoctors();
						break;
					case "4":
						BookAppointment();
						break;
					case "5":
						break;
					case "6":
						Console.WriteLine("Thank you for using the Hospital Management System!");
						HospitalManagement.SaveData();
						Environment.Exit(0);
						break;
					default:
						Console.WriteLine("Invalid choice. Please try again.");
						break;
				}

				Utils.Pause();
			} while (choice != "5");
		}

		/// <summary>
		/// Serializes the patient to the file. 
		/// </summary>
		/// <param name="writer"></param>
		public override void Serialize(StreamWriter writer)
		{
			writer.WriteLine($"1\t{Name}\t{Email}\t{Phone}\t{Address}\t{Password}");
		}
	}
}

