using Godot;
using System;

public partial class CardShaderManager : Sprite2D
{
	// Called when the node enters the scene tree for the first time.
	[Export]private DraggableRigidBody dragBody;
	private ShaderMaterial cardSpriteShader;

	public override void _Ready()
	{
		cardSpriteShader = Material as ShaderMaterial;
		if(dragBody == null)
		{
			dragBody = Owner as DraggableRigidBody;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(cardSpriteShader != null && dragBody != null)
		{
			cardSpriteShader.SetShaderParameter("rot_y_deg",  Mathf.Clamp(Mathf.Lerp(0.0f,dragBody.LinearVelocity.X, delta), -5.0f, 5.0f));
			cardSpriteShader.SetShaderParameter("rot_x_deg",  Mathf.Clamp(Mathf.Lerp(0.0f,-dragBody.LinearVelocity.Y, delta), -5.0f, 5.0f));
			//cardSpriteShader.SetShaderParameter("rot_x_deg", Mathf.Clamp(dragBody.LinearVelocity.X, 0.0f, 1.0f) * 5.0f);
		}
	}
}
