using Godot;
using System;

public partial class ManaContainer : PathFollow2D
{
	// Called when the node enters the scene tree for the first time.
	[Export]PackedScene manaGemRBPackedScene;
	[Export]Marker2D topMarker;
	[Export]Area2D gemArea;
	[Export]public DraggableRigidBody myGem;
	public GemVisibilityManager gemVisibilityManager;
	
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void InstantiateGemScene(Vector2 position_to_spawn)
	{
		DraggableRigidBody gem_instance = manaGemRBPackedScene.Instantiate<DraggableRigidBody>();
		GetTree().Root.CallDeferred("add_child", gem_instance);
		gem_instance.GlobalPosition = position_to_spawn;
		gem_instance.areaToFollow = gemArea;
		gem_instance.topPoint = topMarker;
		myGem = gem_instance;
		foreach(Node2D i in myGem.GetChildren())
		{
			GemVisibilityManager potential_manager = i as GemVisibilityManager;
			if(potential_manager != null)
			{
				gemVisibilityManager = potential_manager;
			}
		}
		
	}
}
