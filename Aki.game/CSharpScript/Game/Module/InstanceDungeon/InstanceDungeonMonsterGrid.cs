using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonMonsterGrid : GridProxyAbstract<int>
{
	private static class EChildType
	{
		public const int NameText = 0;

		public const int LevelText = 1;

		public const int MonsterIcon = 2;

		public const int ElementLayout = 3;
	}

	public int CurrentInstanceId;

	private int CurrentMonsterId;

	private GenericLayout<TowerElementItem, int>? ElementLayout;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ElementLayout = new GenericLayout<TowerElementItem, int>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateElementItem);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		CurrentMonsterId = data;
		string monsterName = MonsterInfoConfig.Instance.GetMonsterName(CurrentMonsterId);
		GetText(0).SetText(monsterName, true);
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(CurrentInstanceId).Value;
		int num = value.EntityLevel;
		if (num == 0)
		{
			int currentInstanceId = CurrentInstanceId;
			int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
			(bool, int) tuple = ActivityModel.Instance.CheckActivityLevelBelongToType(currentInstanceId);
			bool item = tuple.Item1;
			int item2 = tuple.Item2;
			num = ((!item) ? InstanceDungeonConfig.Instance.GetRecommendLevel(currentInstanceId, curWorldLevel) : ActivityModel.Instance.GetActivityLevelRecommendLevel(currentInstanceId, curWorldLevel, item2));
		}
		LguiUtil.Instance.SetLocalText(GetText(1), "LevelText", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		string monsterIcon = MonsterInfoConfig.Instance.GetMonsterIcon(CurrentMonsterId);
		SetTextureByPath(monsterIcon, GetTexture(2));
		MonsterInfo value2 = MonsterInfoConfig.Instance.GetMonsterInfoConfig(data).Value;
		List<int> data2 = new List<int>(value2.ElementIdArrayIter());
		ElementLayout?.RefreshByData(data2);
	}

	private TowerElementItem CreateElementItem()
	{
		return new TowerElementItem();
	}
}
