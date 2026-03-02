namespace KinoAfisha.Models;

public class Film
{
    public int Id { get; set; }
    public string? Title { get; set; }        
    public string? Director { get; set; }     
    public string? Genre { get; set; }        
    public string? Description { get; set; }
    public string? PosterPath { get; set; }
    public List<Session>? Sessions { get; set; } 
}

public class Session
{
    public int Id { get; set; }
    public DateTime StartTime { get; set; }       
    public int FilmId { get; set; }          
}