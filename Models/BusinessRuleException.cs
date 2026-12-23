namespace LibraryManagement.Models;

/// <summary>A library rule was broken (HTTP 409).</summary>
public class BusinessRuleException(string message) : Exception(message);
