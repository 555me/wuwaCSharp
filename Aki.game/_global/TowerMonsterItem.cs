using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TowerMonsterItem : GridProxyAbstract<int>
{
	private enum EChildType
	{
		NameText,
		LevelText,
		MonsterTexture,
		ElementLayout
	}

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
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		string monsterIcon = MonsterInfoConfig.Instance.GetMonsterIcon(data);
		SetTextureByPath(monsterIcon, GetTexture(2));
		MonsterInfo value = MonsterInfoConfig.Instance.GetMonsterInfoConfig(data).Value;
		int[] data2 = value.ElementIdArray();
		ElementLayout?.RefreshByData(data2);
		string monsterName = MonsterInfoConfig.Instance.GetMonsterName(data);
		GetText(0).SetText(monsterName, true);
		TowerConfig value2 = TowerClimbConfig.Instance.GetTowerInfo(TowerModel.Instance.CurrentSelectFloor).Value;
		int instanceId = value2.InstanceId;
		int recommendLevel = InstanceDungeonConfig.Instance.GetRecommendLevel(instanceId, WorldLevelModel.Instance.CurWorldLevel);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_InstanceDungeonRecommendLevel_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(recommendLevel));
	}

	public void SetLevelText(int level)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_InstanceDungeonRecommendLevel_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
	}

	private TowerElementItem CreateElementItem()
	{
		return new TowerElementItem();
	}
}
