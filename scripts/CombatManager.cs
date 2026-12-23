using Godot;
using System;
using GameStateData;
public partial class CombatManager : Node2D
{
	// Called when the node enters the scene tree for the first time.
	[Export] HandManager handManager;
	[Export] ManaManager manaManager;

	[Export] int startingNumMana = 1;
	public override void _Ready()
	{
		GlobalGameManager.Instance.NumManaChanged += manaManager.ReactToManaChange;
		StartCombat();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(Input.IsActionJustReleased("Debug"))
		{
			NewRound();
		}
	}
	public void StartCombat()
	{
		handManager.DrawMultipleCards(handManager.GetMaxCards());
		manaManager.maxManaGems = GlobalGameManager.Instance.GetMaxMana();
		manaManager.CreateMultipleGems(GlobalGameManager.Instance.GetCurrentMana());
		
	}
	public void EndRound()
	{
		GD.Print("Round ending");
		GlobalGameManager.Instance.currentTurnState = TurnState.NPCActionPhase;
		//Start the logic for handling NPC actions here
	}
	public void NewRound()
	{
		if(startingNumMana < GlobalGameManager.Instance.GetMaxMana())
		{
			startingNumMana += 1;
		}
		manaManager.RefreshGems();
		GlobalGameManager.Instance.currentTurnState = TurnState.CardChoosing;
		GlobalGameManager.Instance.SetNumMana(startingNumMana);
		handManager.DrawMultipleCards(handManager.GetMaxCards());
	}
	
}
