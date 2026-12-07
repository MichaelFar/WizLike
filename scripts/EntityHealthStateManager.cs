using GameStateData;
using Godot;
using System;

public partial class EntityHealthStateManager : Node2D, IDamageable
{
	// Called when the node enters the scene tree for the first time.
	private SpellElements entityElement;

	private float maxHealth;

    private bool canTakeDamage = true;

    private int numShields = 0;
	private float currentHealth;
	[Signal]
	public delegate void EntityReachedZeroHealthEventHandler();
    [Signal]
	public delegate void EntityHealthChangedEventHandler(float damage_taken);
    [Signal]
	public delegate void EntityTookDamageEventHandler(float damage_taken);
    [Signal]
	public delegate void EntityBlockedDamageEventHandler();
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
    public void PopulateValues(EntityData data)
    {
        entityElement = data.element;
        SetMaxHealth(data.maxHealth);
        SetHealth(data.maxHealth);
        numShields = data.numShields;

        
    }
    public bool CanTakeDamage()
    {
        return canTakeDamage;
    }

    public SpellElements GetSpellElement()
    {
        return entityElement;
    }

    public void TakeDamage(float incoming_damage)
    {
        float starting_health = currentHealth;
        if(numShields > 0)
        {
            numShields -= 1;
            
        }
        else
        {
            currentHealth = Mathf.Clamp(currentHealth - incoming_damage, 0.0f, maxHealth);
        }
        

        if(currentHealth == starting_health)
        {
            EmitSignal(SignalName.EntityBlockedDamage);
        }
        else
        {
            EmitSignal(SignalName.EntityHealthChanged, currentHealth / maxHealth);
            EmitSignal(SignalName.EntityTookDamage, starting_health - currentHealth);
        }
		if(currentHealth <= 0.0001f)
		{
			EmitSignal(SignalName.EntityReachedZeroHealth);
		}

    }

    public void SetHealth(float new_health)
    {
        currentHealth = new_health;
    }

	public void SetMaxHealth(float new_max_health)
	{
		maxHealth = new_max_health;
	}
    public void HealHealth(float health_to_heal)
    {
        currentHealth = Mathf.Clamp(currentHealth + health_to_heal, 0.0f, maxHealth);
        EmitSignal(SignalName.EntityHealthChanged, currentHealth / maxHealth);
    }

    public void SetCanTakeDamage(bool is_damageable)
    {
        canTakeDamage = is_damageable;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }
    public float GetCurrentHealth()
    {
        return currentHealth;
    }
}
