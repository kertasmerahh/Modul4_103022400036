using System;
using System.Collections.Generic;
public class KodePaket
{
    private static Dictionary<string, string>tabelKodePaket = new Dictionary<string, string> (){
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
    public static string getKodePaket(string namaPaket)
    {
        //for (int i = 0; i < tabelKodePaket.GetLength(0); i++)
        //{
            //if (tabelKodePaket.ContaintsKey(namaPaket))
            if (tabelKodePaket.ContainsKey(namaPaket))
            {
                return tabelKodePaket[namaPaket];
            }
            else { 
                return "Kode paket tidak ditemukan";
            }
        //}
    }
}
public class MesinKopi
{
    enum State { Off, Standby, Brewing, Maintenace };
    State sekarang = State.Off;
    public void PindahState (string perintah)
    {
        if (sekarang == State.Off && perintah == "Nyalakan")
        {
            sekarang = State.Standby;
            Console.WriteLine("Mesin standby");
        }
        else if (sekarang == State.Standby && perintah == "Mulai")
        {
            sekarang = State.Brewing;
            Console.WriteLine("Mesin mulai menyeduh kopi");
        }
        else if (sekarang == State.Brewing && perintah == "Bersihkan")
        {
            sekarang = State.Standby;
            Console.WriteLine("Mesin standby");
        }
        else if (sekarang == State.Standby && perintah == "Perawatan")
        {
            sekarang = State.Maintenace;
            Console.WriteLine("Mesin dalam perawatan");
        }
        else if (sekarang == State.Maintenace && perintah == "Selesai")
        {
            sekarang = State.Standby;
            Console.WriteLine("Mesin standby");
        }
        else if (sekarang == State.Standby && perintah == "Matikan")
        {
            sekarang = State.Off;
            Console.WriteLine("Mesin mati");
        }
        else
        {
            Console.WriteLine("Perubahan state tidak valid");
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        string input = Console.ReadLine();
        string paket = kodePaket.getKodePaket(input); 
        
        MesinKopi mesin = new MesinKopi();
        mesin.PindahState("Nyalakan");
        mesin.PindahState("Mulai");
        mesin.PindahState("Bersihkan");
        mesin.PindahState("Perawatan");
        mesin.PindahState("Selesai");
        mesin.PindahState("Matikan");
        mesin.PindahState("Hidup");
    }
}