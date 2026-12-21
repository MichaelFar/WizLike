using Godot;
using System;

public partial class GemVisibilityManager : Node2D
{
	// Called when the node enters the scene tree for the first time.
	[Export] public Sprite2D gemBodySprite;
	[Export] public Sprite2D gemShimmerSprite;
	[Export] Color usedColor;
	[Export] Color activeColor;
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void SetActive(bool new_value)
	{
		if(new_value)
		{
			gemBodySprite.SelfModulate = activeColor;
			gemShimmerSprite.Show();
		}
		else
		{
			gemBodySprite.SelfModulate = usedColor;
			gemShimmerSprite.Hide();
		}
	}
}
