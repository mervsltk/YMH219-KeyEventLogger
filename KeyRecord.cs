namespace KeyEventLogger;

/// <summary>Tek bir klavye olayının kaydı.</summary>
public class KeyRecord
{
    public DateTime Zaman { get; }
    public string Olay { get; }   // KeyDown / KeyUp
    public string Tus { get; }

    public KeyRecord(string olay, string tus)
    {
        Zaman = DateTime.Now;
        Olay = olay;
        Tus = tus;
    }

    public override string ToString() => $"{Zaman:yyyy-MM-dd HH:mm:ss.fff} | {Olay,-7} | {Tus}";
}
