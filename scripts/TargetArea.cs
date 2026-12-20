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
	[Export]public EntityComponentManager entityComponentParent;
	[Export]public SubViewport spriteSubViewport;
	[Export]public CollisionShape2D targetShape;
	[Export] public SubViewportContainer subViewportContainer;
	[Export] public ProgressBar healthBar;
	private float outlineValue;

	private string idleAnimName = "";
	private string hurtAnimName = "";
	private string attackAnimName = "";
	
	public override void _Ready()
	{

		UpdateFromEntityData();	
		
	}
	public void UpdateFromEntityData()
	{

		RandomNumberGenerator rand_obj = new RandomNumberGenerator();
		//entityData.currentHealth = entityData.maxHealth;
		float scale_variance = (rand_obj.RandfRange(-entityData.scaleVariance * entityData.scaleMod, entityData.scaleVariance * entityData.scaleMod));
		targetSprite.Vframes = entityData.VFrames;
		targetSprite.Hframes = entityData.HFrames;
		targetSprite.Texture = entityData.entitySprite;
		targetSprite.Material = entityData.outlineShader;
		targetSprite.Scale = new Vector2(entityData.scaleMod + scale_variance, entityData.scaleMod + scale_variance);
		spriteSubViewport.Size *= new Vector2I((int)(entityData.scaleMod),(int)(entityData.scaleMod));
		targetSprite.Position = (Vector2)spriteSubViewport.Size / 2.0f;
		targetShape.GlobalPosition = subViewportContainer.GlobalPosition + targetSprite.Position;
		healthBar.GlobalPosition = new Vector2((subViewportContainer.GlobalPosition.X + targetSprite.Position.X) - (healthBar.Size.X / 2.0f), healthBar.GlobalPosition.Y);
		if(isFriendly)
		{
			Scale = new Vector2(-1.0f, 1.0f);
		}
		outlineValue = entityData.outlineValue;
		EntityHealthStateManager health_manager= entityComponentParent.GetComponent<EntityHealthStateManager>() as EntityHealthStateManager;
		if(health_manager != null)
		{
			health_manager.PopulateValues(entityData);
		}
	}
	public void PlayIdle(float from_position = 0.0f)
	{
		animationPlayer.PlaySection(entityData.animLibraryName + "/"+ "idle", from_position);
		//GD.Print(GetIdleLength() - from_position + " is anim idle time");
		// if(animationPlayer.)
		// {
			
		// }
		// animationPlayer.AnimationFinished += PlayIdle;
		
		//SceneTreeTimer timer = GetTree().CreateTimer(animationPlayer.CurrentAnimationLength - from_position);
		//timer.Timeout += () => PlayIdle();
		
	}
	public float GetIdleLength()
	{
		
		return (float)animationPlayer.GetAnimationLibrary(entityData.animLibraryName).GetAnimation("idle").Length;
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
