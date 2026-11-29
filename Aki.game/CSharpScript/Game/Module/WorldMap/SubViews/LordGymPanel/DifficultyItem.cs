using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.LordGymPanel;

public class DifficultyItem : GridProxyAbstract<IDifficultyItemData>
{
	private GenericLayout<LordGymDifficultyStateItem, ELordGymDifficultyState>? StateLayout;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(4);
		Func<LordGymDifficultyStateItem> gridProxyCreateFunction = CreateStateItem;
		UUIItem? item2 = GetItem(5);
		AActor obj = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
		StateLayout = new GenericLayout<LordGymDifficultyStateItem, ELordGymDifficultyState>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
	}

	private LordGymDifficultyStateItem CreateStateItem()
	{
		return new LordGymDifficultyStateItem();
	}

	public override void Refresh(IDifficultyItemData data, bool isSelected, int gridIndex)
	{
		if (data.NameTextArg != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), data.NameTextId, data.NameTextArg);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), data.NameTextId);
		}
		StateLayout?.RefreshByData(data.StateList);
	}

	public override object GetKey(IDifficultyItemData data, int gridIndex)
	{
		return GridIndex;
	}
}
