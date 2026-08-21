namespace Hospital_Management_System;

/// <summary>
/// Classes that implement this interface can be queried.
/// </summary>
public interface IQueriable // function in here //abstraction 
{
    void ShowMenu();
    string GetInfo();
    void ShowInfo();
    void FindPatient();
    void FindDoctor();
    void ShowPatients();
    void ShowDoctors();
    void ShowAppointments();
    void Run();
}