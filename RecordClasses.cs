 public partial class Kerdes
{
    public string szoveg = "";
    public string[] valaszok = new string[4];
    public int nehezseg;
    public int id = 0;
    public string kepforras = "";

    public Kerdes(int id, string sz, string helyesvalasz, string rosszvalasz1, string rosszvalasz2, string rosszvalasz3, int n, string forras)
    {
        this.id = id;
        this.szoveg = sz;
        this.valaszok[0] = helyesvalasz;
        this.valaszok[1] = rosszvalasz1;
        this.valaszok[2] = rosszvalasz2;
        this.valaszok[3] = rosszvalasz3;
        this.nehezseg = n;
        this.kepforras = forras;
    }

    public Kerdes() {
        this.id = -1;
    }
}

public partial class RanglistaRekord : IComparable<RanglistaRekord>
{
    public string nev;
    public int pont;
    public int ido;
    public RanglistaRekord(string n, int p, int i)
    {
        nev = n;
        pont = p;
        ido = i;
    }

    public int CompareTo(RanglistaRekord? other)
    {
        if (other is null)
        {
            return 1;
        }

        if (pont > other.pont)
        {
            return 1;
        }
        if (pont < other.pont)
        {
            return -1;
        }

        return other.ido.CompareTo(ido);
    }
}