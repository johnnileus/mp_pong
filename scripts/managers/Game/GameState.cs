using System.Collections.Generic;
using Godot;

public class GameState{
    public int PlayerCount {get;  set;}
    public List<int> PlayerIDs  {get;  set;}
    public Dictionary<int, int> Lives { get; set; } = new() ; // <ID, Lives>
    public Dictionary<int, bool> Ready { get; set; } = new() ; // <ID, Lives>
    
    public float TimeStarted { get; set; }
    public float TimePassed { get; set; }
    public int CurrentTick { get; set; }
    

    
}
