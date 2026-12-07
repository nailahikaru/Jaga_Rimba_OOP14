namespace Logika;

public class AksiTidakValidException : Exception
{
    public AksiTidakValidException(string pesan) : base(pesan) { }
    public AksiTidakValidException(string pesan, Exception inner) : base(pesan, inner) { }
}

public class DataProgresRusakException : Exception
{
    public DataProgresRusakException(string pesan) : base(pesan) { }
    public DataProgresRusakException(string pesan, Exception inner) : base(pesan, inner) { }
}