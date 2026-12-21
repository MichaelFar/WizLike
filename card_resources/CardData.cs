using Godot;
using System;
using GameStateData;
[GlobalClass]
public partial class CardData : Resource
{
    [Export]public int castingCost = 1;
    [Export]public int numTargets = 1;
    [Export]public int numPossibleEnemyTargets = 1;
    [Export]public int numPossibleFriendlyTargets = 0;
    [Export]public int minimumFriendlyTargets = 0;
    [Export]public int minimumEnemyTargets = 0;
    [Export]public bool canBeDiscarded = true;
    [Export]public bool endsTurn = false;
    
    [Export] SpellElements SpellType;
    
    public CardData()
    {
        if(minimumEnemyTargets > numPossibleEnemyTargets)
        {
            minimumEnemyTargets = numPossibleEnemyTargets;
        }
        if(minimumFriendlyTargets > numPossibleFriendlyTargets)
        {
            minimumFriendlyTargets = numPossibleFriendlyTargets;
        }
    }

}
