using Godot;
using System;

public partial class DamageEnemyEffect : Node2D, ICombatEffect
{
	// Called when the node enters the scene tree for the first time.
	private TargetArea[] enemyTargets;
	
	[Export]float damage = 3.0f;
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public void SetEnemyTargets(TargetArea[] enemy_targets)
    {
        enemyTargets = enemy_targets;
    }

    public void SetFriendlyTargets(TargetArea[] friendly_targets)
    {
        return;
    }

    public void HandleEnemyTargets()
    {
        foreach (TargetArea i in enemyTargets)
		{
            //GD.Print("Dealing damage");
			EntityHealthStateManager health_manager = i.entityComponentParent.GetComponent<EntityHealthStateManager>() as EntityHealthStateManager;
			if(health_manager != null)
			{
                
				if(health_manager.CanTakeDamage())
				{
					health_manager.TakeDamage(damage);
				}
			}
		}
    }

    public void HandleFriendlyTargets()
    {
        return;
    }

    public void ExecuteEffect()
    {
        HandleEnemyTargets();
    }

}
