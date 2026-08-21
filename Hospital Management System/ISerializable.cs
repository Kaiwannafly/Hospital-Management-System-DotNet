namespace Hospital_Management_System;

/// <summary>
/// Classes that implement this interface can be serialized.
/// </summary>
public interface ISerializable // interface this shown there is a function in here //abstraction
{
    /// <summary>
    /// Serializes the object.
    /// </summary>
    /// <param name="writer"></param>
    void Serialize(StreamWriter writer);
}
