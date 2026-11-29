using System.Collections.Generic;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

public class RecommendElementComponent
{
	private readonly List<MiniElementItem> Elements = new List<MiniElementItem>();

	private readonly UUIItem RecommendItem;

	private readonly UUIItem ElementContent;

	private readonly UUIItem ElementItem;

	private readonly UUIItem LowLevelItem;

	public RecommendElementComponent(UUIItem recommendItem, UUIItem elementContent, UUIItem elementItem, UUIItem lowLevelItem)
	{
		RecommendItem = recommendItem;
		ElementContent = elementContent;
		ElementItem = elementItem;
		LowLevelItem = lowLevelItem;
	}

	public void RefreshElements(int[]? elementList)
	{
		if (elementList == null || elementList.Length == 0)
		{
			RecommendItem.SetUIActive(false);
			return;
		}
		RecommendItem.SetUIActive(true);
		foreach (int elementId in elementList)
		{
			UUIItem val = LguiUtil.Instance.CopyItem(ElementItem, (USceneComponent?)(object)ElementContent);
			Elements.Add(new MiniElementItem(elementId, val, ((UActorComponent)val).GetOwner()));
		}
		ElementItem.SetUIActive(false);
	}

	public void UpdateRecommendLevel(bool canShowLowLevelTips)
	{
		BattleTeamModel instance = BattleTeamModel.Instance;
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		if (instanceId == 0 || TowerModel.Instance.CurrentSelectFloor != -1 || instance.Context.IsMultiInstanceDungeon)
		{
			LowLevelItem.SetUIActive(false);
			return;
		}
		bool flag = InstanceDungeonModel.Instance.CheckPrewarFormationAverageLowLevel(instanceId);
		LowLevelItem.SetUIActive(flag & canShowLowLevelTips);
	}

	public void Destroy()
	{
		foreach (MiniElementItem element in Elements)
		{
			element.Destroy();
		}
		Elements.Clear();
	}
}
