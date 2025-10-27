
string[] puuviljaKorv = { "õunad", "banaanid", "apelsinid" };

Console.WriteLine($"Su korvis on {puuviljaKorv.Length} puuvilja.");

for (int i = 0; i < puuviljaKorv.Length; i++)
{
    Console.WriteLine(puuviljaKorv[i]);
}

//Console.WriteLine(puuviljaKorv[0]);
//Console.WriteLine(puuviljaKorv[1]);
//Console.WriteLine(puuviljaKorv[2]);

puuviljaKorv[0] = "ananassid";
puuviljaKorv[2] = "virsikud";

//Console.WriteLine(puuviljaKorv[0]);
//Console.WriteLine(puuviljaKorv[1]);
//Console.WriteLine(puuviljaKorv[2]);

for  (int i = 0; i < puuviljaKorv.Length; i++)
{
    Console.WriteLine(puuviljaKorv[i]);
}