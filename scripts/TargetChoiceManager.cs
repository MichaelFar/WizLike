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
		
		PopulateTargets();
		SetAppropriateHighlightColor();
		
		StartTargetIdles();
	}

	public void PopulateTargets()
	{
		allTargets = new List<TargetArea>();
		foreach(Node i in GetChildren())
		{
			TargetArea this_area = i as TargetArea;
			if(this_area != null)
			{
				allTargets.Add(this_area);
			}
		}
		foreach(TargetArea i in allTargets)
		{
			i.TargetSelected += () => CheckForTargetLimit();
		}
	}

	public void StartTargetIdles()
	{
		RandomNumberGenerator rand_obj = new RandomNumberGenerator();
		for (int i = 0; i < allTargets.Count; i++)
		{
			
			allTargets[i].PlayIdle(Mathf.Max(rand_obj.Randf(), 0.1f) * allTargets[i].GetIdleLength());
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
		//GD.Print("Highlighting available targets");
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
		
		List<TargetArea> unselected_friendly_targets = new List<TargetArea>();
		List<TargetArea> unselected_enemy_targets = new List<TargetArea>();
		foreach(TargetArea i in friendlyTargets)
		{
			if(!i.isSelected)
			{
				unselected_friendly_targets.Add(i);
			}
			
		}
		if(unselected_friendly_targets.Count ==  friendlyTargets.Count - currentEffectHandler.cardData.numPossibleFriendlyTargets)
		{
			foreach(TargetArea i in unselected_friendly_targets)
			{
				GD.Print(i + " is not selected");
				//i.SetCurrentCard(null, false);
				i.UnhighlightTarget();
			}
		}
		else if(currentEffectHandler.friendlyTargets.Count != currentEffectHandler.cardData.numPossibleFriendlyTargets)
		{
			foreach(TargetArea i in unselected_friendly_targets)
			{
				//GD.Print(i + " is not selected");
				//i.SetCurrentCard(null, false);
				i.HighlightTarget();
			}
		}
		
		foreach(TargetArea i in enemyTargets)
		{
			if(!i.isSelected)
			{
				unselected_enemy_targets.Add(i);
			}
			
		}
		if(unselected_enemy_targets.Count ==  Mathf.Abs(enemyTargets.Count - currentEffectHandler.cardData.numPossibleEnemyTargets))
		{
			foreach(TargetArea i in unselected_enemy_targets)
			{
				GD.Print(i + " is not selected");
				//i.SetCurrentCard(null, false);
				i.UnhighlightTarget();
			}
		}
		else if(currentEffectHandler.enemyTargets.Count != currentEffectHandler.cardData.numPossibleEnemyTargets)
		{
			
			foreach(TargetArea i in unselected_enemy_targets)
			{
				GD.Print("Highlighting unselected enemy target");
				//i.SetCurrentCard(null, false);
				i.HighlightTarget();
			}
		}
		

		
	}
}
