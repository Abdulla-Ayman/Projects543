List<String> names = new List<String>();

names.Add("1");
names.Add("2");
names.Add("3");
names.Add("4");
names.Add("5");
Console.WriteLine(names.Capacity);
Console.WriteLine(names.Count);

names.TrimExcess();

Console.WriteLine(names.Capacity);
Console.WriteLine(names.Count);

names.Add("6");

Console.WriteLine(names.Capacity);
Console.WriteLine(names.Count);