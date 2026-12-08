namespace FountainCityBakery.Branches.Cottongin.Models;

/// <summary>The baker / administrator who is signed in to the console.</summary>
public class Administrator
{
    public Administrator(string username)
    {
        Username = username;
    }

    public string Username { get; }
}
