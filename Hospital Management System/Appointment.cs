using System;
namespace Hospital_Management_System
{
	/// <summary>
	/// Represents an appointment between a doctor and a patient.
	/// </summary>
	public class Appointment : ISerializable
	{
		/// <summary>
		/// The doctor of the appointment.
		/// </summary>
		public Doctor Doctor { get; set; }

		/// <summary>
		/// The patient of the appointment.
		/// </summary>
		public Patient Patient { get; set; }

		/// <summary>
		/// The description of the appointment.
		/// </summary>
		public string Description { get; set; }

		/// <summary>
		/// Initializes a new instance of the Appointment class with the specified doctor, patient and description.
		/// </summary>
		/// <param name="doctor"></param>
		/// <param name="patient"></param>
		/// <param name="description"></param>
		public Appointment(Doctor doctor, Patient patient, string description)
		{
			Doctor = doctor;
			Patient = patient;
			Description = description;
		}

		/// <summary>
		/// Returns a string representation of the appointment.
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
			return $"| {Doctor.Name,-15}| {Patient.Name,-15}| {Description,-25}|";
		}

		/// <summary>
		/// Serializes the appointment to the specified stream writer.
		/// </summary>
		/// <param name="writer"></param>
		public void Serialize(StreamWriter writer)
		{
			writer.WriteLine($"{Doctor.ID}\t{Patient.ID}\t{Description}");
		}
	}
}

