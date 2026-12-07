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
		if(Input.IsActionJustReleased("LeftClick") && cardInArea && cardEligibleToPlay && GlobalGameManager.Instance.currentTurnState != TurnState.TargetChoosing)
		{
			PutCardInZone();
			GlobalGameManager.Instance.currentTurnState = TurnState.TargetChoosing;
			EmitSignal(SignalName.CardChoosingTargets, currentCard);
		}
	}
	public void CheckCardForPlayable(Node2D node)
	{
		DraggableRigidBody potential_card = node as DraggableRigidBody;
		if(potential_card != null && currentCard == null)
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
			
			confirmButton.ButtonUp += currentCard.cardEffectHandler.CastSpell;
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
	public void ResetArea()
	{
		GlobalGameManager.Instance.currentTurnState = TurnState.CardChoosing;
		//currentCard.cardEffectHandler.RemoveAllTargetsFromList();
		currentCard.cardEffectHandler.MinimumTargetsSelected -= () => confirmButton.Show();
		currentCard.cardEffectHandler.MinimumTargetsNOTSelected -= () => confirmButton.Hide();
		confirmButton.ButtonUp -= currentCard.cardEffectHandler.CastSpell;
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
