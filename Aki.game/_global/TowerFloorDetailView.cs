using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerFloorDetailView : UiViewBase
{
	private enum EChildType
	{
		FloorLayout,
		ShowBuffLayout,
		TargetStarLayout,
		MonsterLayout
	}

	private GenericLayout<TowerDetailItem, int>? FloorLayout;

	private GenericLayout<TowerBuffShowItem, long>? BuffShowLayout;

	private GenericLayout<TowerStarsComplexItem, (bool, TowerTarget)>? TargetStarLayout;

	private GenericLayout<TowerMonsterItem, int>? MonsterLayout;

	public TowerFloorDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIGridLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		int currentSelectDifficulties = TowerModel.Instance.CurrentSelectDifficulties;
		FloorLayout = new GenericLayout<TowerDetailItem, int>((UUILayoutBase)(object)GetHorizontalLayout(0), InitFloorItem);
		BuffShowLayout = new GenericLayout<TowerBuffShowItem, long>((UUILayoutBase)(object)GetVerticalLayout(1), InitBuffItem);
		TargetStarLayout = new GenericLayout<TowerStarsComplexItem, (bool, TowerTarget)>((UUILayoutBase)(object)GetVerticalLayout(2), InitTargetStarItem);
		MonsterLayout = new GenericLayout<TowerMonsterItem, int>((UUILayoutBase)(object)GetGridLayout(3), InitMonsterItem);
		Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(TowerModel.Instance.CurrentSelectFloor);
		TowerModel instance = TowerModel.Instance;
		TowerConfig value = towerInfo.Value;
		int[] difficultyAreaAllFloor = instance.GetDifficultyAreaAllFloor(currentSelectDifficulties, value.AreaNum);
		FloorLayout.RefreshByData(difficultyAreaAllFloor);
	}

	protected override void OnBeforeDestroy()
	{
		FloorLayout.ClearChildren();
		FloorLayout = null;
		BuffShowLayout.ClearChildren();
		BuffShowLayout = null;
		TargetStarLayout.ClearChildren();
		TargetStarLayout = null;
		MonsterLayout.ClearChildren();
		MonsterLayout = null;
	}

	private TowerDetailItem InitFloorItem()
	{
		TowerDetailItem towerDetailItem = new TowerDetailItem();
		towerDetailItem.BindOnClickToggle(RefreshView);
		return towerDetailItem;
	}

	private TowerBuffShowItem InitBuffItem()
	{
		return new TowerBuffShowItem();
	}

	private TowerStarsComplexItem InitTargetStarItem()
	{
		return new TowerStarsComplexItem();
	}

	private TowerMonsterItem InitMonsterItem()
	{
		return new TowerMonsterItem();
	}

	private void RefreshView(int towerId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		TowerConfig value = TowerClimbConfig.Instance.GetTowerInfo(towerId).Value;
		BuffShowLayout.RefreshByData(value.ShowBuffs());
		int instanceId = value.InstanceId;
		int levelText = InstanceDungeonConfig.Instance.GetRecommendLevel(instanceId, WorldLevelModel.Instance.CurWorldLevel);
		MonsterLayout.RefreshByData(value.ShowMonsters(), () =>
		{
			foreach (TowerMonsterItem layoutItem in MonsterLayout.GetLayoutItemList())
			{
				layoutItem.SetLevelText(levelText);
			}
		});
		List<(bool, TowerTarget)> list = new List<(bool, TowerTarget)>();
		List<int> floorStarsIndex = TowerModel.Instance.GetFloorStarsIndex(towerId);
		IReadOnlyList<int> readOnlyList = value.TargetConfig();
		for (int num = 0; num < 3; num++)
		{
			if (num < readOnlyList.Count)
			{
				Nullable targetConfig = TowerClimbConfig.Instance.GetTargetConfig(readOnlyList[num]);
				(bool, TowerTarget) item = (floorStarsIndex?.Contains(num) ?? false, targetConfig.Value);
				list.Add(item);
			}
		}
		TargetStarLayout.RefreshByData(list);
	}
}
