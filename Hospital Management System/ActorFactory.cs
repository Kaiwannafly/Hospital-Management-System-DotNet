namespace Hospital_Management_System;

public class ActorFactory
{
    public static Actor CreateActor(string name, string email, string phone, string address, string password, string role)
    {
        return role switch
        {
            "Administrator" => new Administrator(name, email, phone, address, password),
            "Doctor" => new Doctor(name, email, phone, address, password),
            "Patient" => new Patient(name, email, phone, address, password),
            "Receptionist" => new Receptionist(name, email, phone, address, password),
            _ => throw new Exception("Invalid role"),
        };
    }
}
