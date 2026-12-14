using MovieApp;

Console.WriteLine("===Филми за уикенда===");

var list = new MovieList();
list.Add(New Movie {Title = "Matricata", Year = 1999, Rating = 9});
list.Add(New Movie {Title = "Titanik", Year = 1997, Rating = 8});
list.Add(New Movie {Title = "Avatar", Year = 2009, Rating = 7});
list.Add(New Movie {Title = "Interstelar", Year = 2014, Rating = 9});

list.MarkWatched("titanik");
foreach(Movie movie in list.SortedByRating()){
    Console.WriteLine(movie);
}
