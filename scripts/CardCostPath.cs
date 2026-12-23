using Godot;
using System;
using System.Collections.Generic;

public partial class CardCostPath : Path2D
{
	// Called when the node enters the scene tree for the first time.
	[Export]PathFollow2D manaGem;

	private List<PathFollow2D> gemList = new List<PathFollow2D>();
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void SetCost(int cost)
	{
		foreach(PathFollow2D i in gemList)
		{
			i.QueueFree();
		}
		gemList = new List<PathFollow2D>();

		for(int i = 0; i < cost; i++)
		{
			PathFollow2D new_gem = manaGem.Duplicate() as PathFollow2D;
			if(new_gem != null)
			{
				gemList.Add(new_gem);
				new_gem.Show();
				AddChild(new_gem);
				new_gem.ProgressRatio = 0.1f * i;
			}
		}
	}
}
