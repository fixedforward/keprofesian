namespace ProfesiJemaat.Core.MasterList;

public sealed class MasterListFormatException : Exception
{
    public MasterListFormatException(string message) : base(message)
    {
    }

    public MasterListFormatException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
