// See https://aka.ms/new-console-template for more information
using ClassDemoLinq.model;

Console.WriteLine("Hello, World!");


Observations obs = new Observations(true,300);
Console.WriteLine(obs);


Console.WriteLine("Solsort " + obs.First( b => b.Name == "Solsort"));


