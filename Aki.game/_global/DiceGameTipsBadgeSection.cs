using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameTipsBadgeSection : UiPanelBase
{
	private static class EComponents
	{
		public const int PnlVertSkillDetail2 = 0;

		public const int PnlLevelInfo = 1;

		public const int TxtTips = 2;
	}

	private GenericLayout<DiceGameTipsLevelRow, DiceGameTipsLevelRowData>? Rows;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(0);
		Func<DiceGameTipsLevelRow> gridProxyCreateFunction = () => new DiceGameTipsLevelRow();
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		Rows = new GenericLayout<DiceGameTipsLevelRow, DiceGameTipsLevelRowData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	internal void Refresh(string titleKey, IReadOnlyList<DiceGameTipsLevelRowData> rows, Action? refreshed = null)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), titleKey);
		Rows?.RefreshByData(rows, refreshed);
	}

	internal UUIItem? GetRowItem(int index)
	{
		if (index >= 0)
		{
			return Rows?.GetItemByIndex(index);
		}
		return null;
	}
}
