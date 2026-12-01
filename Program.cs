string filename = @"C:\Users\tomáš\Documents\dualne\pocitactextu";
string text = File.ReadAllText(filename);
Console.WriteLine(text);
string[] words = text.Split(' ');
int WordsCount = words.Length;
Console.WriteLine("V texte je " + WordsCount + " " + "slov.");