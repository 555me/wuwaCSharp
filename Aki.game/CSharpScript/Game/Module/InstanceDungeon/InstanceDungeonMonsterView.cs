using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonMonsterView : UiViewBase
{
	private static class EChildCom
	{
		public const int UITextMonsterTips = 0;

		public const int UILayoutMonster = 1;

		public const int UIElementItem = 2;

		public const int UIElementLayout = 3;

		public const int BigTitle = 4;

		public const int SmallTitle = 5;
	}

	public class InstanceDungeonMonsterViewOpenParam
	{
		public int InstanceId { get; set; }

		public InstanceDungeonBuffItem.EBuffInfoType? InfoType { get; set; }
	}

	private int CurrentInstanceId;

	private GenericLayout<TowerElementItem, int>? ElementLayout;

	private GenericLayout<InstanceDungeonMonsterGrid, int>? MonsterLayout;

	public InstanceDungeonMonsterView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonMonsterViewOpenParam instanceDungeonMonsterViewOpenParam = OpenParam as InstanceDungeonMonsterViewOpenParam;
		CurrentInstanceId = instanceDungeonMonsterViewOpenParam.InstanceId;
		switch (instanceDungeonMonsterViewOpenParam.InfoType)
		{
		case InstanceDungeonBuffItem.EBuffInfoType.Buff:
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "PrefabTextItem_3355612697_Text");
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "PrefabTextItem_2611535427_Text");
			break;
		case InstanceDungeonBuffItem.EBuffInfoType.Resistance:
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "WeeklyBossInfo_Text");
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "WeeklyBossInfo_Title");
			break;
		}
		UUIText? text = GetText(0);
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(CurrentInstanceId).Value;
		text.ShowTextNew(value.MonsterTips);
		MonsterLayout = new GenericLayout<InstanceDungeonMonsterGrid, int>((UUILayoutBase)(object)GetGridLayout(1), CreateMonsterItem);
		ElementLayout = new GenericLayout<TowerElementItem, int>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateElementItem);
	}

	protected override void OnBeforeShow()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(CurrentInstanceId).Value;
		MonsterLayout.RefreshByData(new List<int>(value.MonsterPreviewIter()));
		if (value.RecommendElementLength > 0)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			ElementLayout.RefreshByData(new List<int>(value.RecommendElementIter()));
		}
		else
		{
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		MonsterLayout.ClearChildren();
	}

	private InstanceDungeonMonsterGrid CreateMonsterItem()
	{
		return new InstanceDungeonMonsterGrid
		{
			CurrentInstanceId = CurrentInstanceId
		};
	}

	private TowerElementItem CreateElementItem()
	{
		return new TowerElementItem();
	}
}
