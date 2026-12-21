using Godot;
using System;

public partial class PlayerLabel : Control
{
	
	[Export] private Label _label;
	[Export] private ColorRect _colorRect;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}
	
	public void SetName(string name){
		_label.Text = name;
	}

	public void SetReady(bool ready){
		_colorRect.Color = ready ? Colors.Green : Colors.Red;

	}

	public void Hide(){
		_label.Visible = false;
		_colorRect.Visible = false;
	}
 }
