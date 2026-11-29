using Godot;
using System;

public partial class TargetChoiceManager : Node2D
{
	// Called when the node enters the scene tree for the first time.
	[Export] public Color eligibleEnemyTargetColor;
	[Export] public Color eligibleAllyTargetColor;
	[Export] public Color selectedTargetColor;
	[Export] public TargetArea[] allTargets;
	
	public override void _Ready()
	{
		SetAppropriateHighlightColor();
	}

	public void SetAppropriateHighlightColor()
	{
		foreach(TargetArea i in allTargets)
		{
			if(true)//Replace with check for enemy and allies, placeholder body for now
			{
				i.SetHighlightColor(eligibleEnemyTargetColor);
				i.defaultColor = eligibleEnemyTargetColor;
				i.selectedColor = selectedTargetColor;
			}
			
		}
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void HighlightAvailableTargets(DraggableRigidBody source_card)
	{
		
		foreach(TargetArea i in allTargets)
		{
			if(true) //Replace with check for if a target can be chosen per the rules of the card
			{
				
				i.HighlightTarget();
				i.SetCurrentCard(source_card);
				i.canBeTargeted = true;
			}
				
		}
	}
	public void UnhighlightAvailableTargets()
	{
		GD.Print("Highlighting targets");
		foreach(TargetArea i in allTargets)
		{
			i.UnhighlightTarget();
			i.SetCurrentCard(null);
			i.canBeTargeted = false;
		}
	}
}
