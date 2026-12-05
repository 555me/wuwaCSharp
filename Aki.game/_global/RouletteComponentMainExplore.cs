using System.Collections.Generic;
using CSharpScript.Core.Common;

public class RouletteComponentMainExplore : RouletteComponentMain
{
	protected override List<(List<int>, ERouletteComponentNode, ERouletteGridType)>? GetRouletteInfoMap()
	{
		return ViewProxy.GetExploreRouletteDataMap();
	}

	protected override EGridBehavior JudgeGridStateByData(int id, ERouletteGridType gridType)
	{
		bool flag = id != 0;
		bool flag2 = gridType == ERouletteGridType.EquipItem;
		EGridBehavior? eGridBehavior = RouletteGridForbiddenSettings.CheckGridSpecialState(ERouletteViewType.Main, gridType, id);
		if (!flag && !flag2)
		{
			return EGridBehavior.Empty;
		}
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
			if (isEmpty)
			{
				text = null;
			}
			else
			{
				RouletteGridBase? currentGrid = GetCurrentGrid();
				text = ((currentGrid != null && currentGrid.Data.UseType == EGridUseType.SwitchOnly) ? "Text_ExploreToolsSwitchPC_Text" : "Text_ExploreToolsSwitchPC_Text02");
			}
		}
		else if (Info.Instance.IsInGamepad())
		{
			RouletteGridBase? currentGrid2 = GetCurrentGrid();
			bool flag = currentGrid2 == null || currentGrid2.Data.State != EGridBehavior.Normal;
			if (CurrentGridIndex != -1 && !flag)
			{
				RouletteGridBase? currentGrid3 = GetCurrentGrid();
				text = ((currentGrid3 != null && currentGrid3.Data.UseType == EGridUseType.SwitchOnly) ? "Text_ExploreToolsSwitchPC_Text" : "Text_ExploreToolsSwitchPC_Text02");
			}
		}
		SetTipsActive(text != null);
		return text;
	}
}
