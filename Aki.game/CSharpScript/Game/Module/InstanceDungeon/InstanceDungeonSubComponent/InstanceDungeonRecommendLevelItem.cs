using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.TowerDefence;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonRecommendLevelItem : UiPanelBase
{
	private enum EChildType
	{
		RecommendLevelText
	}

	private InstanceDungeonRecommendLevelItemData? ItemDataHandle;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (ItemDataHandle != null)
		{
			RefreshItem(ItemDataHandle.Level);
		}
	}

	public void RefreshItem(TowerDefenseRecommendLevel level)
	{
		if (InAsyncLoading())
		{
			ItemDataHandle = new InstanceDungeonRecommendLevelItemData
			{
				Level = level
			};
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), level.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(level.Level));
		}
	}
}
