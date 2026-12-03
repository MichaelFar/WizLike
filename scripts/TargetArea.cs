using Godot;
using System;

public partial class TargetArea : Area2D
{
	// Called when the node enters the scene tree for the first time.
	[Export] public Sprite2D targetSprite;
	public Color selectedColor;
	public Color defaultColor;
	private EffectHandler currentCardEffect;
	public bool canBeTargeted = false;
	[Signal]
	public delegate void TargetSelectedEventHandler();
	public bool isSelected = false;
	[Export]public bool isEnemy = true;
	[Export]public bool isFriendly = false;
	[Export]public EntityData entityData;
	[Export]public AnimationPlayer animationPlayer;
	private float outlineValue;
	public override void _Ready()
	{
		entityData.currentHealth = entityData.maxHealth;
		targetSprite.Vframes = entityData.VFrames;
		targetSprite.Hframes = entityData.HFrames;
		targetSprite.Texture = entityData.entitySprite;
		targetSprite.Material = entityData.outlineShader;
		targetSprite.Scale = new Vector2(entityData.scaleMod, entityData.scaleMod);
		outlineValue = entityData.outlineValue;
		GD.Print(entityData.entityAnimLibrary.ResourceName + "/"+ entityData.entityAnimLibrary.GetAnimationList()[0]);
		animationPlayer.Play((entityData.entityAnimLibrary.GetAnimationList()[0]));

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void SetHighlightColor(Color new_color)
	{
		ShaderMaterial highlight_shader = targetSprite.Material as ShaderMaterial;
		if(highlight_shader != null)
		{
			highlight_shader.SetShaderParameter("outline_tint", new_color);

		}
	}
	public void HighlightTarget()
	{
		ShaderMaterial highlight_shader = targetSprite.Material as ShaderMaterial;
		if(highlight_shader != null)
		{
			highlight_shader.SetShaderParameter("outline_width", outlineValue);

		}
	}
	public void UnhighlightTarget()
	{
		ShaderMaterial highlight_shader = targetSprite.Material as ShaderMaterial;
		if(highlight_shader != null)
		{
			highlight_shader.SetShaderParameter("outline_width", 0.0f);
			//int("highlight shader is not null");
		}
	}
	public void HandleClick(Node viewport, InputEvent this_event, int shape_idx)
	{
		if(canBeTargeted)
		{
			if(this_event.IsActionReleased("LeftClick"))
			{
				if(currentCardEffect != null)
				{
					currentCardEffect.ToggleTargetInCurrentList(this);
					EmitSignal(SignalName.TargetSelected);
					if(currentCardEffect.TargetInList(this))
					{
						//GD.Print("Selecting target");
						isSelected = true;
						SetHighlightColor(selectedColor);	
					}
					else
					{
						//int("Unselecting target");
						isSelected = false;
						SetHighlightColor(defaultColor);
					}
					
				}
			}
		}
	}
	public void SetCurrentCard(DraggableRigidBody this_card, bool make_untargetable = true)
	{
		if(this_card == null)
		{
			if(currentCardEffect != null)
			{
				if(currentCardEffect.TargetInList(this))
				{
					currentCardEffect.ToggleTargetInCurrentList(this);
				}		
			}

			
			if(make_untargetable)
			{
				currentCardEffect = null;
				canBeTargeted = false;
				SetHighlightColor(defaultColor);
				
			}
			else
			{
				//GD.Print("Unhighlighting target");
				UnhighlightTarget();
			}

			
			
			isSelected = false;
			return;
		}
		
		
		currentCardEffect = this_card.cardEffectHandler;
	}


}
