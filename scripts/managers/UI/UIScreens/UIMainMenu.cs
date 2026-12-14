using Godot;
using System;

public partial class UIMainMenu : UIBase{

    [Export] private PackedScene _networkMenu;

    [Export] private Button _play;
    [Export] private Button _quit;
	
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        _play.Pressed += OnPlayPressed;
        _quit.Pressed += OnQuitPressed;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    private void OnPlayPressed(){
        UIManager.Instance.AddUI(_networkMenu);
        
    }

    private void OnQuitPressed(){
        GetTree().Quit();
    }
}