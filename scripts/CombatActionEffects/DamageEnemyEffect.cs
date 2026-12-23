using Godot;
using System;

public partial class DamageEnemyEffect : Node2D, ICombatEffect
{
	// Called when the node enters the scene tree for the first time.
	private TargetArea[] enemyTargets;
	
	[Export]float damage = 3.0f;
    [Export]public float timeToExecute = 0.3f;
    [Export]private string textDescription; 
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

        ExecuteEffect(0, enemyTargets);
		

    }
	public void ExecuteEffect(int effect_index, TargetArea[] targets)
	{
		if(targets.Length == effect_index)
		{
			return;
		}
		EntityHealthStateManager health_manager = targets[effect_index].entityComponentParent.GetComponent<EntityHealthStateManager>() as EntityHealthStateManager;
        if(health_manager != null)
        {
            
            if(health_manager.CanTakeDamage())
            {
                health_manager.TakeDamage(damage);
            }
        }
		SceneTreeTimer timer = GetTree().CreateTimer(timeToExecute);
		timer.Timeout += () => ExecuteEffect(effect_index + 1, targets);
		//return new EffectAndIndex(effect_index, combat_effect);
	}

    public void HandleFriendlyTargets()
    {
        return;
    }

    public void ExecuteEffect()
    {
        HandleEnemyTargets();
    }

    public float GetEffectTime()
    {
        return timeToExecute;
    }

    public string GetDescription()
    {
        return String.Format(textDescription, (int)damage);
    }

}
