using Godot;
using System;

public partial class EntityComponentManager : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public Node GetComponent<T>()
	{
		foreach(Node i in GetChildren())
		{
			if(i is T)
			{
				return i;
			}
		}
		return null;
		
	}
}
