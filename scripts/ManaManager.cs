using Godot;
using System;
using System.Collections.Generic;

public partial class ManaManager : Node2D
{
	// Called when the node enters the scene tree for the first time.
	[Export]public Path2D manaPath;
	public int maxManaGems = 10;
	[Export]public PackedScene[] manaContainerScenes;
	public List<ManaContainer> manaContainerList = new List<ManaContainer>();
	public override void _Ready()
	{
		//maxManaGems = GlobalGameManager.Instance.GetMaxMana();
		//CreateMultipleGems(GlobalGameManager.Instance.GetCurrentMana());
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void CreateGem()
	{
		if(manaContainerList.Count == maxManaGems)
		{
			return;
		}
		ManaContainer mana_container_instance = manaContainerScenes[0].Instantiate<ManaContainer>();
		manaPath.AddChild(mana_container_instance);
		manaContainerList.Add(mana_container_instance);
		mana_container_instance.InstantiateGemScene(Vector2.Zero);
		ReadjustGemPositions();
		
	}
	public void ReadjustGemPositions()
	{
		float ratio_per_gem = (1.0f / ((manaContainerList.Count) + 1.0f));
		float current_ratio = 0.0f;
		
		foreach(ManaContainer i in manaContainerList)
		{
			current_ratio += ratio_per_gem;
			i.ProgressRatio = current_ratio;
			
		}
	}
	public void CreateMultipleGems(int num_gems)
	{
		if(num_gems < 1)
		{
			return;
		}
		SceneTreeTimer timer = GetTree().CreateTimer(0.2f);
		timer.Timeout += () => CreateMultipleGems(num_gems - 1);
		CreateGem();
		
	}
	public bool SpendGems(int num_to_spend)
	{
		
		
		for(int i = 0; i < num_to_spend; i++)
		{
			manaContainerList[i].gemVisibilityManager.SetActive(false);
			GD.Print("Setting active to false");
		}
		
		ReadjustGemPositions();
		return true;
	}
	public void ReactToManaChange(int mana_change)
	{
		if(mana_change == manaContainerList.Count)
		{
			return;
		}
		if(mana_change > manaContainerList.Count)
		{
			CreateMultipleGems(mana_change - manaContainerList.Count);
		}
		else
		{
			SpendGems(manaContainerList.Count - mana_change);
		}
	}
	public void RefreshGems()
	{
		foreach(ManaContainer i in manaContainerList)
		{
			i.gemVisibilityManager.SetActive(true);
		}
	}
	public void DestroyGems(int num_to_destroy)
	{
		List<int> gem_removal_indices = new List<int>();
		for(int i = 0; i < num_to_destroy; i++)
		{

			manaContainerList[i].myGem.QueueFree();
			manaContainerList[i].QueueFree();
			
			gem_removal_indices.Add(i);
		}
		
		
		foreach(int i in gem_removal_indices)
		{
			manaContainerList.RemoveAt(0);
		}
	}

}
