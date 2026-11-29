using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueOpSelectView : MapRogueOp
{
	public Action? CloseViewFunc;

	public Action? UpdateViewFunc;

	public int MaxSelectCount;

	public int CurrentSelectCount;

	public bool CanGiveUp;

	private bool Lock;

	public override int StepSize { get; set; } = 1;

	public bool IsMax => CurrentSelectCount >= MaxSelectCount;

	public override string ToString()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 5);
		defaultInterpolatedStringHandler.AppendLiteral("[SelectView] IncId:");
		defaultInterpolatedStringHandler.AppendFormatted(IncId);
		defaultInterpolatedStringHandler.AppendLiteral(" Type:");
		SelectViewOp selectViewOp = Data.SelectViewOp;
		Nullable value;
		if (selectViewOp == null)
		{
			value = null;
		}
		else
		{
			RogueResOption rogueResOption = selectViewOp.RogueResOption;
			value = ((rogueResOption != null) ? new Nullable(rogueResOption.RogueResDataType) : ((Nullable)null));
		}
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(" Cur:");
		defaultInterpolatedStringHandler.AppendFormatted(CurrentSelectCount);
		defaultInterpolatedStringHandler.AppendLiteral(" Max:");
		defaultInterpolatedStringHandler.AppendFormatted(MaxSelectCount);
		defaultInterpolatedStringHandler.AppendLiteral(" Lock:");
		defaultInterpolatedStringHandler.AppendFormatted(Lock);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	protected override void OnUpdate(MapRogueGameInfo gameInfo)
	{
		RogueResOption rogueResOption = Data.SelectViewOp.RogueResOption;
		MaxSelectCount = rogueResOption.MaxSelectCount;
		CurrentSelectCount = rogueResOption.UseSelectCount;
		CanGiveUp = rogueResOption.CanGiveUp;
		UpdateViewFunc?.Invoke();
		Lock = false;
	}

	public IList<RogueResGainData> GetGainDataList()
	{
		return new List<RogueResGainData>((IEnumerable<RogueResGainData>)Data.SelectViewOp.RogueResOption.RogueResGainDatas);
	}

	public void Select(int index)
	{
		if (Lock)
		{
			return;
		}
		Lock = true;
		OpExecuteClientId = index;
		ExecuteOp((bool success) =>
		{
			if (!success)
			{
				Lock = false;
			}
		});
	}

	public void SelectAll(List<int> indexList)
	{
		if (Lock)
		{
			return;
		}
		Lock = true;
		ExecuteOpMultiSelect(indexList, (bool success) =>
		{
			if (!success)
			{
				Lock = false;
			}
		});
	}

	protected override void OnStartExecute(MapRogueGameInfo gameInfo)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected I4, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		RogueResOption rogueResOption = Data.SelectViewOp.RogueResOption;
		if (rogueResOption == null)
		{
			return;
		}
		RogueResDataType rogueResDataType = rogueResOption.RogueResDataType;
		switch (rogueResDataType - 1)
		{
		case 3:
			UiManager.Instance.OpenView(EUiViewName.RogueBattleBuyRoleView, IncId);
			return;
		case 4:
			UiManager.Instance.OpenView(EUiViewName.RogueBattleRoleBuffSelectView, IncId);
			return;
		case 0:
			UiManager.Instance.OpenView(EUiViewName.RogueBattleSelectTokenView, IncId);
			return;
		case 1:
		case 2:
			return;
		}
		if ((int)rogueResDataType == 10)
		{
			UiManager.Instance.OpenView(EUiViewName.MapRogueRewardView, IncId);
		}
	}

	protected override void OnExecute(MapRogueGameInfo gameInfo)
	{
	}

	protected override void OnFinish(MapRogueGameInfo gameInfo)
	{
	}

	protected override void OnDelete(MapRogueGameInfo gameInfo)
	{
		CloseViewFunc?.Invoke();
	}
}
