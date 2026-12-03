using Godot;
using System;
using GameStateData;
public interface IDamageable
{
    public bool CanTakeDamage();
    public SpellElements GetSpellElement();
    public void TakeDamage(float incoming_damage);

    public void SetHealth(float new_health);

    public void HealHealth(float health_to_heal);

    public void SetCanTakeDamage(bool is_damageable);

}
