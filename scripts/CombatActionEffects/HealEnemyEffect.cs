using Godot;
using System;

public partial class HealEnemyEffect : Node2D, ICombatEffect
{
	// Called when the node enters the scene tree for the first time.
	private TargetArea[] enemyTargets;
	
	[Export]float healValue = 3.0f;
    [Export]float timeToExecute = 1.0f;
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
        foreach (TargetArea i in enemyTargets)
		{
            //GD.Print("Dealing damage");
			EntityHealthStateManager health_manager = i.entityComponentParent.GetComponent<EntityHealthStateManager>() as EntityHealthStateManager;
			if(health_manager != null)
			{
                
				health_manager.HealHealth(healValue);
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

    public float GetEffectTime()
    {
        return timeToExecute;
    }

    public string GetDescription()
    {
       return String.Format(textDescription, (int)healValue);
    }

}
