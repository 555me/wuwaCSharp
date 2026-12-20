using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using UnrealEngine;

public class RouletteComponentMainStunt : RouletteComponentMain
{
	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override List<(List<int>, ERouletteComponentNode, ERouletteGridType)>? GetRouletteInfoMap()
	{
		return ViewProxy.GetExploreRouletteDataMap();
	}

	protected override EGridBehavior JudgeGridStateByData(int id, ERouletteGridType gridType)
	{
		if (id == 0)
		{
			return EGridBehavior.Empty;
		}
		EGridBehavior? eGridBehavior = RouletteGridForbiddenSettings.CheckGridSpecialState(ERouletteViewType.Main, gridType, id);
		if (eGridBehavior.HasValue)
		{
			return eGridBehavior.Value;
		}
		return EGridBehavior.Normal;
	}

	protected override void RefreshRouletteItem()
	{
		SetTipsActive(bActive: false);
	}

	protected override string? GetRefreshTips(bool isEmpty)
	{
		string text = null;
		if (Info.Instance.IsInTouch())
		{
			text = (isEmpty ? "Text_ProbeToolFunctionNotice3_Text" : "Text_ExploreToolsSwitchMobile_Text");
		}
		else if (Info.Instance.IsInKeyBoard())
		{
			if (!isEmpty)
			{
				text = "Text_ExploreToolsSwitchPC_Text02";
			}
		}
		else if (Info.Instance.IsInGamepad())
		{
			RouletteGridBase? currentGrid = GetCurrentGrid();
			bool flag = currentGrid == null || currentGrid.Data.State != EGridBehavior.Normal;
			if (CurrentGridIndex != -1 && !flag)
			{
				text = "Text_ExploreToolsSwitchPC_Text02";
			}
		}
		SetTipsActive(text != null);
		return text;
	}
}
