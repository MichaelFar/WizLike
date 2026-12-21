using Godot;
using System;
using System.Collections.Generic;

public partial class EntityCombatActionManager : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public List<ICombatEffect> combatOptions = new List<ICombatEffect>();
	public override void _Ready()
	{
		foreach(Node2D i in GetChildren())
		{
			ICombatEffect potential_combat_effect = i as ICombatEffect;
			if(potential_combat_effect != null)
			{
				combatOptions.Add(potential_combat_effect);
			}
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
