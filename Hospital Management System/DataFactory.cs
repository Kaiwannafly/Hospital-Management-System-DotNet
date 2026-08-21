using System;
namespace Hospital_Management_System
{
	/// <summary>
	/// Represents a factory for loading and saving data.
	/// </summary>
	public class DataFactory
	{
		/// <summary>
		/// The file name for the actors.
		/// </summary>
		public readonly string ACTORS_FILE = "actors.txt";
		/// <summary>
		/// The file name for the appointments.
		/// </summary>
		public readonly string APPOINTMENTS_FILE = "appointments.txt";

		/// <summary>
		/// The instance of the DataFactory class. 
		/// This class implements the singleton pattern to ensure that only one instance of the class is ever created.
		/// </summary>
		private static DataFactory? instance;
		private DataFactory() { }

		/// <summary>
		/// Gets the instance of the DataFactory class.
		/// </summary>
		public static DataFactory Instance
		{
			get
			{
				// If the instance is null, create a new instance.
				instance ??= new DataFactory();
				return instance;
			}
		}

		/// <summary>
		/// Loads the actors from the file.
		/// </summary>
		/// <returns>The list of actors.</returns>
		public List<Actor> LoadActors()
		{
			// Create an empty list of actors.
			List<Actor> actors = new();
			// Open the file for reading, in case the file doesn't exist, create a new file.
			using (StreamReader reader = new(File.Open(ACTORS_FILE, FileMode.OpenOrCreate)))
			{
				string line;
				// While there are lines to read, read a line and split it by tab.
				while ((line = reader.ReadLine()) != null)
				{
					string[] data = line.Split('\t');
					string type = data[0];
					string name = data[1];
					string email = data[2];
					string phone = data[3];
					string address = data[4];
					string password = data[5];
					Actor actor;

					// Switch on the type of the actor to create the correct actor.
					switch (type)
					{
						case "1":
							actor = new Patient(name, email, phone, address, password);
							break;
						case "2":
							actor = new Doctor(name, email, phone, address, password);
							break;
						case "3":
							actor = new Administrator(name, email, phone, address, password);
							break;
						default:
							actor = new Receptionist(name, email, phone, address, password);
							break;
					}

					// Add the actor to the list.
					actors.Add(actor);
				}
			}
			
			return actors;
		}


		/// <summary>
		/// Saves the actors to the file.
		/// </summary>
		/// <param name="actors"></param>
		public void SaveActors(List<Actor> actors)   // save actor 
		{
			// Open the file for writing, in case the file doesn't exist, create a new file.
			using StreamWriter writer = new(File.Open(ACTORS_FILE, FileMode.OpenOrCreate));

			// Write each actor to the file.
			foreach (Actor actor in actors)
			{
				actor.Serialize(writer);
			}
		}

		/// <summary>
		/// Loads the appointments from the file.
		/// </summary>
		/// <param name="actors"></param>
		public void LoadAppointments(List<Actor> actors)
		{
			// Open the file for reading, in case the file doesn't exist, create a new file.
			using StreamReader reader = new(File.Open(APPOINTMENTS_FILE, FileMode.OpenOrCreate));
			string line;

			// While there are lines to read, read a line and split it by tab.
			while ((line = reader.ReadLine()) != null)
			{
				string[] data = line.Split('\t');
				int doctorID = int.Parse(data[0]);
				int patientID = int.Parse(data[1]);
				string description = data[2];

				// Find corresponding doctor and patient.
				Doctor? doctor = actors.Find(actor => actor.ID == doctorID) as Doctor;
				Patient? patient = actors.Find(actor => actor.ID == patientID) as Patient;

				// If both doctor and patient are found, book the appointment.
				if (doctor != null && patient != null)
				{
					patient.Doctor = doctor;
					doctor.Patients.Add(patient);
					HospitalManagement.BookAppointment(doctor, patient, description);
				}
			}
		}

		/// <summary>
		/// Saves the appointments to the file.
		/// </summary>
		/// <param name="appointments"></param>
		public void SaveAppointments(List<Appointment> appointments)
		{
			// Open the file for writing, in case the file doesn't exist, create a new file.
			using StreamWriter writer = new(File.Open(APPOINTMENTS_FILE, FileMode.OpenOrCreate));

			// Write each appointment to the file.
			foreach (Appointment appointment in appointments)
			{
				appointment.Serialize(writer);
			}
		}
	}
}

