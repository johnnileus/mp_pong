using Godot;
using System;

public partial class Paddle : CharacterBody3D
{
	public PaddleZone ParentZone;
    [Signal] public delegate void PaddleHitEventHandler();
	
	
}
