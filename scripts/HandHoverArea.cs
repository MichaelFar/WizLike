using Godot;
using System;

public partial class HandHoverArea : Area2D
{
	// Called when the node enters the scene tree for the first time.
	[Export]private Path2D handPath;
	[Export]private Marker2D originMarker;
	[Export]private Marker2D hoverMarker;
	public override void _Ready()
	{
		OnMouseExit();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	
	public void OnMouseEntered()
	{
		handPath.GlobalPosition = originMarker.GlobalPosition;
	}
	public void OnMouseExit()
	{
		handPath.GlobalPosition = hoverMarker.GlobalPosition;
	}
}
