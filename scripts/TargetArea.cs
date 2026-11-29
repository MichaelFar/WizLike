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
	public override void _Ready()
	{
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
			highlight_shader.SetShaderParameter("outline_width", 0.1f);

		}
	}
	public void UnhighlightTarget()
	{
		ShaderMaterial highlight_shader = targetSprite.Material as ShaderMaterial;
		if(highlight_shader != null)
		{
			highlight_shader.SetShaderParameter("outline_width", 0.0f);

		}
	}
	public void HandleClick(Node viewport, InputEvent this_event, int shape_idx)
	{
		if(canBeTargeted)
		{
			if(this_event.IsActionReleased("LeftClick"))
			{
				if(currentCardEffect !=null)
				{
					currentCardEffect.ToggleTargetInCurrentList(this);
					if(currentCardEffect.TargetInList(this))
					{
						SetHighlightColor(selectedColor);	
					}
					else
					{
						SetHighlightColor(defaultColor);
					}
				}
			}
		}
	}
	public void SetCurrentCard(DraggableRigidBody this_card)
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
				
			canBeTargeted = false;
			currentCardEffect = null;
			SetHighlightColor(defaultColor);
			return;
		}
		currentCardEffect = this_card.cardEffectHandler;
	}


}
