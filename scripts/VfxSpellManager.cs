using Godot;
using System;

public partial class VfxSpellManager : Node2D
{
	// Called when the node enters the scene tree for the first time.
	[Export]public AnimationPlayer animationPlayer;
	[Export]public string libraryName;
	public Action _AnimationFinished;
	[Export]
	public bool isEnemy = false;
	public float animTime = 0.0f;
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void PlayHit(Vector2 position_to_play)
	{
		GlobalPosition = position_to_play;
		
		
		animationPlayer.Play(libraryName+ "/hit");
		animTime = (float)animationPlayer.CurrentAnimationLength;
		GD.Print("Playing hit");
		//animationPlayer.AnimationFinished += EmitAnimationFinished;
	}
	public void EmitAnimationFinished()
	{
		_AnimationFinished.Invoke();
		GD.Print("Emitting animation finished");
		//animationPlayer.AnimationFinished -= EmitAnimationFinished;
	}
}
