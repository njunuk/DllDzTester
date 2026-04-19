class Program
{
    public static void Main(string[] args)
    {
        //classna
        //1
        Message message = new Message();
        message.Show();
        //2
        NumOps  no = new NumOps();
        no.SetNum(6);
        Console.WriteLine("sempel: " + no.isSimple());
        Console.WriteLine("parne: " + no.isParne());
        Console.WriteLine("fact: " + no.Factorial());
        //3
        Drib d1 = new Drib();
        d1.setDrib(1, 2);
        Drib d2 = new Drib();
        d2.setDrib(1, 4);
        d1.Add(d2);
        Console.WriteLine("drib result: " + d1.Result());
        //dz
        //1
        Geometry geo = new Geometry();
        Console.WriteLine("square: " + geo.SquareArea(5));
        Console.WriteLine("square: " + geo.ReactangeArea(4, 8));
        Console.WriteLine("triangle: " + geo.Triangle(10));
        //2
        Textwork tw = new Textwork();
        tw.SetText("obo!?!obo");
        Console.WriteLine("palindrom: "+tw.Palyndrome());
        Console.WriteLine(tw.Reverse());
        Console.WriteLine("symbols: "+tw.CountSpecialSymbols());
        //3
        Checker ch = new Checker();
        ch.SetX("name1");
        Console.WriteLine("name: " + ch.Name());
        ch.SetX("21");
        Console.WriteLine("age: " + ch.Age());
        ch.SetX("38000067");
        Console.WriteLine("phone: " + ch.Number());
        ch.SetX("gmail@gmail.com");
        Console.WriteLine("mail: " + ch.Email());
    }
}