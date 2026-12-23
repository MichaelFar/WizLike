using Godot;
using System;

public partial class BaseCardControlScene : Control
{
	// Called when the node enters the scene tree for the first time.
	[Export] public Label cardNameLabel;
	[Export] public Label descriptionLabel;
	[Export] public CardCostPath cardCostPath;
	[Export] PanelContainer largeCardPanel;
	[Export] Panel titlePanel;
	[Export] Panel descriptionPanel;
	[Export] Color BGColor;
	[Export] Color textBoxColor;
	[Export] Color borderColor;
	public override void _Ready()
	{
		StyleBoxFlat sb = titlePanel.GetThemeStylebox("panel") as StyleBoxFlat;
		sb.BgColor = textBoxColor;
		sb.BorderColor = borderColor;
		sb = descriptionPanel.GetThemeStylebox("panel") as StyleBoxFlat;
		sb.BgColor = textBoxColor;
		sb.BorderColor = borderColor;
		sb = largeCardPanel.GetThemeStylebox("panel") as StyleBoxFlat;
		sb.BgColor = textBoxColor;
		sb.BorderColor = borderColor;

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void UpdateCardCost(int new_cost)
	{
		cardCostPath.SetCost(new_cost);
	}
	
	
}
