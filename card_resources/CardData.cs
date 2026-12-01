using Godot;
using System;
[GlobalClass]
public partial class CardData : Resource
{
    [Export]public int castingCost = 1;
    [Export]public int numTargets = 1;
    [Export]public int numPossibleEnemyTargets = 1;
    [Export]public int numPossibleFriendlyTargets = 0;
    [Export]public int minimumFriendlyTargets = 0;
    [Export]public int minimumEnemyTargets = 0;
    [Flags]
    public enum SpellElements
    {
        Fire = 1 << 1,
        Water = 1 << 2,
        Earth = 1 << 3,
        Air = 1 << 4,

        //FireAndWater = Fire | Water,
    }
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
