using Godot;
using System;
using GameStateData;

namespace GameStateData
{
    public enum TurnState {CardChoosing, TargetChoosing, NPCActionPhase};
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

    private TurnState _currentTurnState = TurnState.CardChoosing;
    [Signal]
	public delegate void GameStateChangedEventHandler(int new_current_state);
    [Signal]
	public delegate void NumManaChangedEventHandler(int change);

    public TurnState currentTurnState  // property
    {
        get { return _currentTurnState;}   // get method
        set { _currentTurnState = value; EmitSignal(SignalName.GameStateChanged, (int)_currentTurnState); GD.Print("Turn state is now " + value);}  // set method
    }
    private int _numMana = 1;
    private string name; // field

    public int numMana   // property
    {
        get { return _numMana; }   // get method
        set { _numMana = value;}  // set method
    }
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
    public int GetCurrentMana()
    {
        return numMana;
    }
    public int GetMaxMana()
    {
        return maxMana;
    }
    public bool SpendMana(int num_mana_to_spend)
    {
        if(num_mana_to_spend > numMana)
        {
            return false;
        }
        SetNumMana(numMana - num_mana_to_spend);
        
        return true;
    }
    public void SetNumMana(int new_value)
    {
        numMana = new_value;
        EmitSignal(SignalName.NumManaChanged, numMana);
    }
}
