using System;

namespace Hospital_Management_System
{
	/// <summary>
	/// Represents an actor in the system. The base class for all actors.
	/// An actor has to implement IQueriable and ISerializable interfaces.
	/// </summary>
	public abstract class Actor : IQueriable, ISerializable //implement these two 
	{
		/// <summary>
		/// The next ID to be assigned to an actor.
		/// </summary>
		private static int nextID = 100000;

		/// <summary>
		/// The ID of the actor.
		/// </summary>
		public int ID { get; private set; }

		/// <summary>
		/// The name of the actor.
		/// </summary>
		public string Name { get; set; }

		/// <summary>
		/// The email of the actor.
		/// </summary>
		public string Email { get; set; }

		/// <summary>
		/// The phone number of the actor.
		/// </summary>
		public string Phone { get; set; }

		/// <summary>
		/// The address of the actor.
		/// </summary>
		public string Address { get; set; }

		/// <summary>
		/// The password of the actor.
		/// </summary>
		public string Password { get; set; }

		/// <summary>
		/// Initializes a new instance of the Actor class with the specified name, email, phone, address and password.
		/// </summary>
		/// <param name="name"></param>
		/// <param name="email"></param>
		/// <param name="phone"></param>
		/// <param name="address"></param>
		/// <param name="password"></param>
		public Actor(string name, string email, string phone, string address, string password)
		{
			ID = nextID++;
			Name = Utils.ToTitleCase(name);
			Email = email;
			Phone = phone;
			Address = Utils.ToTitleCase(address);
			Password = password;
		}

		/// <summary>
		/// Returns a string representation of the actor in one line.
		/// </summary>
		/// <returns>A string representation of the actor</returns>
		public override string ToString()
		{
			return $"| {ID,-10}| {Name,-15}| {Email,-25}| {Phone,-15}| {Address,-35}|";
		}

		/// <summary>
		/// Returns a string represent the information of the actor.
		/// </summary>
		/// <returns>Returns a string represent the information of the actor.</returns>
		public virtual string GetInfo()
		{
			string output = "";
			output += $"ID: {ID}\n";
			output += $"Name: {Name}\n";
			output += $"Email: {Email}\n";
			output += $"Phone: {Phone}\n";
			output += $"Address: {Address}\n";
			return output;
		}

		/// <summary>
		/// Abstract methods
		/// </summary>
		public abstract void ShowMenu();
		public abstract void ShowInfo();
		public abstract void FindPatient();
		public abstract void FindDoctor();
		public abstract void ShowPatients();
		public abstract void ShowDoctors();
		public abstract void ShowAppointments();
		public abstract void Run();


		/// <summary>
		/// Serializes the actor to a file.
		/// </summary>
		/// <param name="writer"></param>
		public virtual void Serialize(StreamWriter writer)
		{
			writer.WriteLine($"{Name}\t{Email}\t{Phone}\t{Address}\t{Password}");
		}
	}
}


