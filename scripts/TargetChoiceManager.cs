using Godot;
using System;
using System.Collections.Generic;

public partial class TargetChoiceManager : Node2D
{
	// Called when the node enters the scene tree for the first time.
	[Export] public Color eligibleEnemyTargetColor;
	[Export] public Color eligibleAllyTargetColor;
	[Export] public Color selectedTargetColor;
	public List<TargetArea> allTargets = new List<TargetArea>();

	public List<TargetArea> friendlyTargets = new List<TargetArea>();
	public List<TargetArea> enemyTargets = new List<TargetArea>();

	private EffectHandler currentEffectHandler;
	
	public override void _Ready()
	{
		
		foreach(Node i in GetChildren())
		{
			TargetArea this_area = i as TargetArea;
			if(this_area != null)
			{
				allTargets.Add(this_area);
			}
		}
		SetAppropriateHighlightColor();
		foreach(TargetArea i in allTargets)
		{
			
			
			i.TargetSelected += () => CheckForTargetLimit();
			
		}
	}

	public void SetAppropriateHighlightColor()
	{
		friendlyTargets = new List<TargetArea>();
		enemyTargets = new List<TargetArea>();
		foreach(TargetArea i in allTargets)
		{
			if(i.isEnemy)//Replace with check for enemy and allies, placeholder body for now
			{
				GD.Print("Enemy found");
				i.SetHighlightColor(eligibleEnemyTargetColor);
				i.defaultColor = eligibleEnemyTargetColor;
				i.selectedColor = selectedTargetColor;
				enemyTargets.Add(i);

			}
			else if(i.isFriendly)
			{
				GD.Print("Friendly found");
				i.SetHighlightColor(eligibleAllyTargetColor);
				i.defaultColor = eligibleAllyTargetColor;
				i.selectedColor = selectedTargetColor;
				friendlyTargets.Add(i);
			}
			
		}
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void HighlightAvailableTargets(DraggableRigidBody source_card)
	{
		if(source_card != null)
		{
			currentEffectHandler = source_card.cardEffectHandler;
		}

		if(currentEffectHandler != null)
		{
			foreach(TargetArea i in allTargets)
			{
				if(currentEffectHandler.cardData.numPossibleEnemyTargets > 0 && i.isEnemy) //Replace with check for if a target can be chosen per the rules of the card
				{
					i.HighlightTarget();
					i.SetCurrentCard(source_card);
					i.canBeTargeted = true;
				}
				else if(currentEffectHandler.cardData.numPossibleFriendlyTargets > 0 && i.isFriendly)
				{
					i.HighlightTarget();
					i.SetCurrentCard(source_card);
					i.canBeTargeted = true;
				}
					
			}
		}
	}
	public void UnhighlightAvailableTargets()
	{
		GD.Print("Highlighting targets");
		currentEffectHandler = null;
		foreach(TargetArea i in allTargets)
		{
			i.UnhighlightTarget();
			i.SetCurrentCard(null);
			i.canBeTargeted = false;
		}
	}
	
	public void CheckForTargetLimit()
	{
		int num_friendly_selected_targets = 0;
		foreach(TargetArea i in friendlyTargets)
		{
			if(i.isSelected)
			{
				num_friendly_selected_targets += 1;
			}
			
		}
		if(num_friendly_selected_targets >= currentEffectHandler.cardData.numPossibleFriendlyTargets)
		{
			foreach(TargetArea i in friendlyTargets)
			{
				if(!i.isSelected)
				{
					
					i.SetCurrentCard(null, false);
					i.UnhighlightTarget();
				}
				
			}
		}


		int num_enemy_selected_targets = 0;
		foreach(TargetArea i in enemyTargets)
		{
			if(i.isSelected)
			{
				num_enemy_selected_targets += 1;
			}
			
		}
		if(num_enemy_selected_targets >= currentEffectHandler.cardData.numPossibleEnemyTargets)
		{
			foreach(TargetArea i in enemyTargets)
			{
				if(!i.isSelected)
				{
					
					i.SetCurrentCard(null, false);
					i.UnhighlightTarget();
					
				}
				
			}
		}

		
	}
}
