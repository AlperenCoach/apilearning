namespace VideoGameApi
{
    public class VideoGame
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        public string? Platform { get; set; }

        public string? Developer { get; set; }

        public string? Publisher { get; set; }
    }


    public class FirstOrDefault
    {
        public string? Title { get; set; }

        public string? Platform { get; set; }

        public string? Developer { get; set; }

        public string? Publisher { get; set; }
    }
}



    public class VideoGame
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Platform { get; set; } = "";
        public int Year { get; set; }
    }

    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Genre { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
public class GameCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class GameReadDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
