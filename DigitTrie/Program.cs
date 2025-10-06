// See https://aka.ms/new-console-template for more information

var dict = new DictionaryTrie<string>();

dict.Add("apple", "リンゴ");
dict.Add("banana", "バナナ");
dict.Add("car", "車");

Console.WriteLine(dict["apple"]); // リンゴ

Console.WriteLine(dict.ContainsKey("banana")); // True
dict.Remove("banana");
Console.WriteLine(dict.ContainsKey("banana")); // False