	int antalTal;
     double summa = 0, input, maxtal = int.MinValue, minsttal=int.MaxValue;
     Console.Write("Antal tal som ska matas in? ");
antalTal = Convert.ToInt32(Console.ReadLine());
for (int i=1; i <= antalTal; i++)
{

     	Console.Write("Skriv värde " + i + ": ");
          input = Convert.ToDouble(Console.ReadLine());
    summa = summa + input;
 //       if(i == 1)
 //   {
  //      minsttal = input;
  //      maxtal = input;
  //  }
  //Detta koden är till om vi inte skriver minvalue och maxvalue.
    if (input > maxtal)
    {
        maxtal = input;
    }
    if (minsttal > input)
    {
        minsttal = input;
    }
}
Console.WriteLine("Medelvärdet är: " + (summa / antalTal));
Console.WriteLine("Högsta talet är " + maxtal);
Console.WriteLine("minsta talet är " + minsttal);