
using System.Net;
using lesson_14_LINQ_Metods;

var cities = new List<City> {
    new City { Id = 1, Name = "Astana" },
    new City { Id = 2, Name = "Almaty" },
    new City { Id = 3, Name = "Dushanbe" },
    new City { Id = 4, Name = "Moscow" },
    new City { Id = 5, Name = "Berlin" }
};

var people = new List<Person> {
    new Person { Id = 1, Name = "Anuar", Age = 30, CityId = 1 },
    new Person { Id = 2, Name = "Ivan", Age = 25, CityId = 2 },
    new Person { Id = 3, Name = "Alisher", Age = 5, CityId = 1 },
    new Person { Id = 4, Name = "Igor", Age = 30, CityId = 3 },
    new Person { Id = 5, Name = "Dmitry", Age = 4, CityId = 2 },
    new Person { Id = 6, Name = "Sardor", Age = 45, CityId = 3 }
};

//1
// var result = people.Where(p=>p.Age>25).Select(p=>p.Name);

//2

// var result = people.OrderBy(p=>p.Age).ThenBy(p=>p.Name).Select(p=>p.Name);


//3
// var result = people.OrderBy(p=>p.Name[0]).Select(p=>p.Name);


//4
// var result = people.Join(cities, p => p.CityId, c => c.Id, (p, c) => $"{p.Name} - {c.Name}");




// var result = from p in people
//             join c in cities on p.CityId equals c.Id
//             select $"{p.Name} - {c.Name}";


//5


// var result = people.Where(p=>p.Name[0]=='A' || p.Name[0]=='I' || p.Name[0]=='O' || p.Name[0]=='U' || p.Name[0]=='E' || p.Name[0]=='Y').Sum(p=>p.Age);
// Console.WriteLine(result);


//6
var result = people.GroupBy(p=>p.Name[0]);
foreach(var group in result)
{
    Console.WriteLine($"Group: {group.Key}");
    foreach(var person in group)
    {
        Console.WriteLine($" - {person.Name}");
    }
}

