namespace LibraryManagement.Models;

/// <summary>The requested record does not exist (HTTP 404).</summary>
public class NotFoundException(string entity, int id) : Exception($"{entity} {id} was not found.");
