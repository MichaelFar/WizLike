using Godot;
using System;
using GameStateData;

namespace GameStateData
{
    public enum TurnState {BeginTurn, CardChoosing, PayForCost, TargetChoosing, EndTurn};
    [Flags]
    public enum SpellElements
    {
        Fire = 1 << 1,
        Water = 1 << 2,
        Earth = 1 << 3,
        Air = 1 << 4,

        //FireAndWater = Fire | Water,
    }
    
}
public partial class GlobalGameManager : Node
{
    public static GlobalGameManager Instance { get; private set; }

    private TurnState _currentTurnState = TurnState.BeginTurn;
    [Signal]
	public delegate void GameStateChangedEventHandler(int new_current_state);

    public TurnState currentTurnState  // property
    {
        get { return _currentTurnState;}   // get method
        set { _currentTurnState = value; EmitSignal(SignalName.GameStateChanged, (int)_currentTurnState);}  // set method
    }
    public int numMana = 1;
    int maxMana = 10;

    public HandManager playerHandManager;
    public override void _Ready()
    {
        Instance = this;
    }
    public bool HasEnoughMana(int card_cast_cost_check = 0)
    {
        return card_cast_cost_check <= numMana;
    }
    
}
