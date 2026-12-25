using Godot;
using System;

public partial class DamageEnemyEffect : Node2D, ICombatEffect
{
	// Called when the node enters the scene tree for the first time.
	private TargetArea[] enemyTargets;
	
	[Export]float damage = 3.0f;
    [Export]public float timeToExecute = 0.3f;
    [Export]private string textDescription; 
    [Export]private VfxSpellManager vfxSpellManager;
    private Action _execute_effect;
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

        ExecuteEffectPerTarget(0, enemyTargets);
		

    }
	public void ExecuteEffectPerTarget(int target_index, TargetArea[] targets)
	{
        vfxSpellManager._AnimationFinished -= _execute_effect;
        
		if(targets.Length == target_index)
		{
			return;
		}
		EntityHealthStateManager health_manager = targets[target_index].entityComponentParent.GetComponent<EntityHealthStateManager>() as EntityHealthStateManager;
        if(health_manager != null)
        {
            
            if(health_manager.CanTakeDamage())
            {
                health_manager.TakeDamage(damage);
            }
        }
        _execute_effect = () => {ExecuteEffectPerTarget(target_index + 1, targets);};
        
        vfxSpellManager.PlayHit(targets[target_index].GlobalPosition);
        timeToExecute = vfxSpellManager.animTime * targets.Length;
        
        vfxSpellManager._AnimationFinished +=  _execute_effect;
		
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
    public void DealDamage()
    {
        
    }

}
