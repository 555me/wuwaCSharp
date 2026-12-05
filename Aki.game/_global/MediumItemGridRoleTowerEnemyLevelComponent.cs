using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridRoleTowerEnemyLevelComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int LevelText = 0;
	}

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

	protected override string GetResourceId()
	{
		return "UiItem_EnemyLevel";
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is int num))
		{
			SetActive(visibility: false);
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "Text_InstanceDungeonRecommendLevel_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		SetActive(visibility: true);
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
