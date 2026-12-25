using Godot;
using System;
using GameStateData;
public partial class PlayArea : Area2D
{
	// Called when the node enters the scene tree for the first time.
	[Export]private Marker2D topMarker;
	private DraggableRigidBody currentCard;
	[Export]
	private Button cancelButton;
	[Export]
	private Button confirmButton;
	[Signal]
	public delegate void PotentialCardInAreaEventHandler(DraggableRigidBody card);
	[Signal]
	public delegate void CardChoosingTargetsEventHandler(DraggableRigidBody card);
	[Signal]
	public delegate void CardLeftZoneEventHandler();
	[Signal]
	public delegate void CardSpentEventHandler(DraggableRigidBody card);
	[Signal]
	public delegate void CardDoneCastingEventHandler();
	private bool cardEligibleToPlay = false;
	
	private bool cardInArea = false;

	
	public override void _Ready()
	{
		confirmButton.Hide();
		cancelButton.Hide();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(Input.IsActionJustReleased("LeftClick") && cardInArea && cardEligibleToPlay && GlobalGameManager.Instance.currentTurnState == TurnState.CardChoosing)
		{
			PutCardInZone();
			GlobalGameManager.Instance.currentTurnState = TurnState.TargetChoosing;
			EmitSignal(SignalName.CardChoosingTargets, currentCard);
		}
	}
	public void CheckCardForPlayable(Node2D node)
	{
		DraggableRigidBody potential_card = node as DraggableRigidBody;
		if(potential_card != null && currentCard == null && GlobalGameManager.Instance.currentTurnState == TurnState.CardChoosing)
		{
			currentCard = potential_card;
			cardInArea = true;
			cardEligibleToPlay = currentCard.cardEffectHandler.CanCast();
		}
	}
	private void PutCardInZone()
	{
		if(currentCard != null)
		{
			currentCard.areaToFollow = this;
			
			currentCard.topPoint = topMarker;
			currentCard.cardEffectHandler.MinimumTargetsSelected += () => confirmButton.Show();
			currentCard.cardEffectHandler.MinimumTargetsNOTSelected += () => confirmButton.Hide();
			if(currentCard.cardEffectHandler.cardData.endsTurn)
			{
				
				CombatManager combat_manager = GetParent() as CombatManager;
				if(combat_manager != null)
				{
					GD.Print("This card ends turn!");
					CardDoneCasting += combat_manager.EndRound;
				}
			}
			confirmButton.ButtonUp += CheckForRecastThenCast;//currentCard.cardEffectHandler.CastSpell;
			if(currentCard.cardEffectHandler.AllMinimumTargetsSelected())
			{
				confirmButton.Show();
				
			}
			//currentCard.Freeze = true;
			cancelButton.Show();
			//confirmButton.Show();
			EmitSignal(SignalName.PotentialCardInArea, currentCard);	
		}
			
	}
	private void CheckForRecastThenCast()
	{
		if(GlobalGameManager.Instance.HasEnoughMana(currentCard.cardEffectHandler.cardData.castingCost))
		{
			cancelButton.Hide();
			confirmButton.Hide();
			
			currentCard.cardEffectHandler.LastEffectTriggered += HandleSpentCard;
			currentCard.cardEffectHandler.CastSpell();
			//Potential if statement for multicast goes here
			
		}
		
	}
	private void HandleSpentCard()
	{
		GD.Print("Handling spent card");
		EmitSignal(SignalName.CardSpent, currentCard);
		
		ResetArea();
		// if(!currentCard.cardEffectHandler.cardData.endsTurn)
		// {
		// 	GlobalGameManager.Instance.currentTurnState = TurnState.CardChoosing;
		// }
		
	}
	public void ResetArea()
	{
		
		GlobalGameManager.Instance.currentTurnState = TurnState.CardChoosing;
		
		//currentCard.cardEffectHandler.RemoveAllTargetsFromList();
		if(currentCard != null)
		{
			currentCard.cardEffectHandler.MinimumTargetsSelected -= () => confirmButton.Show();
			currentCard.cardEffectHandler.MinimumTargetsNOTSelected -= () => confirmButton.Hide();
			if(currentCard.cardEffectHandler.cardData.endsTurn)
			{
				CombatManager combat_manager = GetParent() as CombatManager;
				if(combat_manager != null)
				{
					if(currentCard.cardEffectHandler.hasBeenCast)
					{
						EmitSignal(SignalName.CardDoneCasting);
					}
					
					CardDoneCasting -= combat_manager.EndRound;
				}
			}
		}
		
		confirmButton.ButtonUp -= CheckForRecastThenCast;
		
		currentCard = null;
		cardEligibleToPlay = false;
		
		cardInArea = false;
		EmitSignal(SignalName.CardLeftZone);	

		cancelButton.Hide();
		confirmButton.Hide();

	}
	public void CheckCardExit(Node2D node)
	{
		
		if(node as DraggableRigidBody == currentCard)
		{
			cardInArea = false;	
			currentCard = null;
		}
		
	}
	
}
