using Godot;
using System;

//Please note that 'enemy' and 'friendly' refer to the player's perspective
//Even if the interface is implemented by a class intended to be used by the enemy AI
public interface ICombatEffect
{
    public void SetEnemyTargets(TargetArea[] enemy_targets);
    public void SetFriendlyTargets(TargetArea[] friendly_targets);
    public void HandleEnemyTargets();
    public void HandleFriendlyTargets();
    public void ExecuteEffect();
    public float GetEffectTime();
    public string GetDescription();
}
