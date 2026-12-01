using System.Collections.Generic;
using Godot;

public  class GameState{
    public Dictionary<int, int> Scores { get; set; } = new() ; // <ID, Score>
    
    public float TimeStarted { get; set; }
    public float TimePassed { get; set; }
    public int CurrentTick { get; set; }
    
    
}
