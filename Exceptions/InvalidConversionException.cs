namespace UnitConverter.Exceptions
{
    public class InvalidConversionException : Exception
    {
        public InvalidConversionException(string message)
            : base(message)
        {
        }
    }
}