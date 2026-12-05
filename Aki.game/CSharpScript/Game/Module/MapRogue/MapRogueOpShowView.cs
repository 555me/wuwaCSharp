using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueOpShowView : MapRogueOp
{
	public bool AutoFinish = true;

	public override int StepSize { get; set; } = 1;

	public override string ToString()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 3);
		defaultInterpolatedStringHandler.AppendLiteral("[ShowView] IncId:");
		defaultInterpolatedStringHandler.AppendFormatted(IncId);
		defaultInterpolatedStringHandler.AppendLiteral(" Step:");
		defaultInterpolatedStringHandler.AppendFormatted(CurrentStep);
		defaultInterpolatedStringHandler.AppendLiteral(" SubType:");
		ShowViewOp showViewOp = Data.ShowViewOp;
		defaultInterpolatedStringHandler.AppendFormatted((showViewOp != null) ? new Nullable(showViewOp.ShowViewType) : ((Nullable)null));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	protected override void OnUpdate(MapRogueGameInfo gameInfo)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)Data.ShowViewOp.ShowViewType == 5)
		{
			ExecuteInMapView = false;
		}
	}

	protected override void OnStartExecute(MapRogueGameInfo gameInfo)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected I4, but got Unknown
		ShowViewOp showViewOp = Data.ShowViewOp;
		if (showViewOp != null)
		{
			ShowViewType showViewType = showViewOp.ShowViewType;
			switch (showViewType - 1)
			{
			case 0:
				UiManager.Instance.OpenView(EUiViewName.MapRogueGridTakeView, IncId);
				break;
			case 4:
				UiManager.Instance.OpenView(EUiViewName.RogueBattleSettleView, Data.ShowViewOp.InstResultView);
				break;
			case 5:
				UiManager.Instance.OpenView(EUiViewName.RogueBattleRoleStarUpView, IncId);
				break;
			case 6:
				UiManager.Instance.OpenView(EUiViewName.RogueBattleTokenSelectResultView, IncId);
				break;
			case 1:
			case 2:
			case 3:
				break;
			}
		}
	}

	protected override void OnExecute(MapRogueGameInfo gameInfo)
	{
		if (AutoFinish)
		{
			Execute(gameInfo);
		}
	}

	protected override void OnFinish(MapRogueGameInfo gameInfo)
	{
	}

	protected override bool OnBeforeStartExecuteCheck(MapRogueGameInfo gameInfo)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		ShowViewOp showViewOp = Data.ShowViewOp;
		if (showViewOp == null)
		{
			return false;
		}
		if ((int)showViewOp.ShowViewType == 6)
		{
			return !UiManager.Instance.IsViewOpen(EUiViewName.RogueBattleRoleBuffSelectView);
		}
		return true;
	}
}
