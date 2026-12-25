using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class EffectHandler : Node2D, ICastable
{
	// Called when the node enters the scene tree for the first time.
	[Export]public CardData cardData;
	[Export]public BaseCardControlScene cardControl;
	private List<TargetArea> currentTargets = new List<TargetArea>();
	public List<TargetArea> enemyTargets = new List<TargetArea>();
	public List<TargetArea> friendlyTargets = new List<TargetArea>();
	[Signal]
	public delegate void MinimumTargetsSelectedEventHandler();
	[Signal]
	public delegate void MinimumTargetsNOTSelectedEventHandler();
	[Signal]
	public delegate void LastEffectTriggeredEventHandler();
	public bool hasBeenCast = false;
	public override void _Ready()
	{
		UpdateCardControl();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public bool CanCast()
    {
		return GlobalGameManager.Instance.HasEnoughMana(cardData.castingCost);
		
    }
	public void UpdateCardControl()
	{
		if(cardControl != null)
		{
			cardControl.UpdateCardCost(cardData.castingCost);
			string description = "";
			foreach(Node i in GetChildren())
			{
				ICombatEffect combat_effect = i as ICombatEffect;
				if(combat_effect != null)
				{
					description += combat_effect.GetDescription() + ". ";
				}
			}
			cardControl.descriptionLabel.Text = description;
		}
		
	}
	
    public void CastSpell()
    {

        ActivateEffect(0);
		GlobalGameManager.Instance.SpendMana(cardData.castingCost);
		hasBeenCast = true;

    }
	public void ActivateEffect(int effect_index)
	{
		if(GetChildren().Count == effect_index)
		{
			GD.Print("Last effect triggered");
			EmitSignal(SignalName.LastEffectTriggered);
			return;
		}
		ICombatEffect combat_effect = GetChildren()[effect_index] as ICombatEffect;
		combat_effect.SetEnemyTargets(enemyTargets.ToArray());
		combat_effect.SetFriendlyTargets(friendlyTargets.ToArray());
		combat_effect.ExecuteEffect();
		SceneTreeTimer timer = GetTree().CreateTimer(combat_effect.GetEffectTime());
		timer.Timeout += () => ActivateEffect(effect_index + 1);
		//return new EffectAndIndex(effect_index, combat_effect);
	}
	public void ToggleTargetInCurrentList(TargetArea new_target)
	{
		if(currentTargets.Contains(new_target))
		{
			currentTargets.Remove(new_target);
		}
		else
		{
			currentTargets.Add(new_target);
		}
		
		if(enemyTargets.Contains(new_target))
		{
			GD.Print("Removing enemy target to effect handler");
			enemyTargets.Remove(new_target);
		}
		else if(new_target.isEnemy && cardData.numPossibleEnemyTargets > enemyTargets.Count)
		{
			GD.Print("Adding enemy target to effect handler");
			enemyTargets.Add(new_target);
		}

		if(friendlyTargets.Contains(new_target))
		{
			GD.Print("Removing friendly target to effect handler");
			friendlyTargets.Remove(new_target);
		}
		else if(new_target.isFriendly && cardData.numPossibleFriendlyTargets > friendlyTargets.Count)
		{
			GD.Print("Adding friendly target to effect handler");
			friendlyTargets.Add(new_target);
		}
		GD.Print("minumum friendly targets: " + cardData.minimumFriendlyTargets + "\n and current friendly targets is: " + friendlyTargets.Count);
		GD.Print("minumum enemy targets: " + cardData.minimumEnemyTargets + "\n and current enemy targets is: " + enemyTargets.Count);
		if(AllMinimumTargetsSelected())
		{
			EmitSignal(SignalName.MinimumTargetsSelected);
			GD.Print("All minimum targets selected");
		}
		else
		{
			EmitSignal(SignalName.MinimumTargetsNOTSelected);
			GD.Print("All minimum not targets selected " + "enemy target count is " + enemyTargets.Count + ": friendly target cound is " + friendlyTargets.Count);
		}
		string current_targets = string.Join<TargetArea>(",", currentTargets);
		GD.Print(current_targets);
		
	}
	public bool TargetInList(TargetArea target_to_check)
	{
		return currentTargets.Contains(target_to_check);
	}
	public void RemoveAllTargetsFromList()
	{
		
	}
	public bool AllMinimumTargetsSelected()
	{
		return (enemyTargets.Count >= cardData.minimumEnemyTargets) && (friendlyTargets.Count >= cardData.minimumFriendlyTargets);
		
		
	}
}
