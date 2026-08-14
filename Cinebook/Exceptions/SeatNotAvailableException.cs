namespace Cinebook.Exceptions
{
    public class SeatNotAvailableException : Exception
    {
        public SeatNotAvailableException(string SeatCode)
            : base($"Kursi {SeatCode} sudah dipesan oleh pengguna lain.")
        {

        }
    }
}
