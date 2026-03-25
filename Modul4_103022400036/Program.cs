public class KodePaket
{
    private string[,] tabelKodePaket = {
        {"Basic "    , "P201"},
        {"Standard " , "P202"},
        {"Premium "  , "P203"},
        {"Unlimited ", "P204"},
        {"Gaming "   , "P205"},
        {"Streaming ", "P206"},
        {"Family "   , "P207"},
        {"Business " , "P208"},
        {"Student "  , "P209"},
        {"Traveler " , "P210"},
    };
    public string getKodePaket(string namaPaket)
    {
        for (int i = 0; i < tabelKodePaket.GetLength(0); i++)
        {
            if (tabelKodePaket[i, 0] == namaPaket)
            {
                return tabelKodePaket[i, 1];
            }
        }
        return "Kode paket tidak ditemukan";
    }
}


class Program
{
    static void Main(string[] args)
    {
        KodePaket kodePaket = new KodePaket();
        Console.WriteLine("Kode Paket Basic"  + kodePaket.getKodePaket("Basic"));
    }
}