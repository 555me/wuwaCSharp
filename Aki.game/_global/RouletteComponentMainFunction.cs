using System.Collections.Generic;

public class RouletteComponentMainFunction : RouletteComponentMain
{
	protected override List<(List<int>, ERouletteComponentNode, ERouletteGridType)>? GetRouletteInfoMap()
	{
		if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(ERouletteType.Function, out RouletteListDataBase value))
		{
			return value.GetRouletteDataMap();
		}
		return null;
	}

	protected override EGridBehavior JudgeGridStateByData(int id, ERouletteGridType gridType)
	{
		bool flag = id != 0;
		EGridBehavior? eGridBehavior = RouletteGridForbiddenSettings.CheckGridSpecialState(ERouletteViewType.Main, gridType, id);
		if (!flag)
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
		SetTipsActive(bActive: true);
	}

	protected override string? GetRefreshTips(bool isEmpty)
	{
		string text = null;
		if (!isEmpty)
		{
			text = "Text_FuncToolsSwitchPC_Text";
		}
		SetTipsActive(text != null);
		return text;
	}
}
