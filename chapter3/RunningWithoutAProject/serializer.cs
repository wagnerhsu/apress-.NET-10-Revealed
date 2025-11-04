#:package Newtonsoft.Json@13.0.3
using Newtonsoft.Json;
var person = new { Name = "Alex", Age = 34 };
string json = JsonConvert.SerializeObject(person);
Console.WriteLine(json);