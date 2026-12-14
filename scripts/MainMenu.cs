using Godot;
using System;

public partial class MainMenu : Node3D
{
	
    [Export] private PackedScene _mainMenu;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		UIManager.Instance.AddUI(_mainMenu);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
