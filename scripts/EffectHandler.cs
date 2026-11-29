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
	public override void _Ready()
	{
		UpdateCostLabel();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public bool CanCast()
    {
        return GlobalGameManager.Instance.HasEnoughMana(cardData.castingCost);
		
    }
	public void UpdateCostLabel()
	{
		if(cardControl != null)
		{
			cardControl.costLabel.Text = cardData.castingCost.ToString();
		}
		
	}

    public void CastSpell(TargetArea[] targets)
    {
        throw new NotImplementedException();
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
}
