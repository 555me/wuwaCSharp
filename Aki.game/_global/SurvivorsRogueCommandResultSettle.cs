using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;

public class SurvivorsRogueCommandResultSettle : SurvivorsRogueCommandBase
{
	private static class EResultSettleReason
	{
		public const int EarlyExit = 0;

		public const int PlayerDeath = 1;

		public const int SuccessPass = 2;

		public const int OutSettle = 3;
	}

	private const int TIME_DEATH_DELAY = 3000;

	public SurvivorsRogueCommandResultSettle(ESurvivorsRogueCommandType type)
		: base(type)
	{
	}

	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
		defaultInterpolatedStringHandler.AppendLiteral("[Settle] Reason: ");
		ResultView? viewInfo = GetViewInfo();
		defaultInterpolatedStringHandler.AppendFormatted((viewInfo != null) ? new int?(viewInfo.Reason) : ((int?)null));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	protected override void OnUpdate()
	{
	}

	protected override void Back2Fore()
	{
	}

	protected override void Fore2Back()
	{
	}

	protected override void OnStartExecute()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		ResultView? viewInfo = GetViewInfo();
		if (viewInfo != null && viewInfo.Reason == 1)
		{
			int num = ConfigCommonParamById.GetIntConfig("SurvivorsDeathDelaySettleTime") ?? 3000;
			UiLayer.Instance.SetShowMaskLayer("SurvivorsRogueSettleView.DelayOpen", show: true);
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				OpenView(EUiViewName.SurvivorsRogueSettleView, isMultipleView: false);
				UiLayer.Instance.SetShowMaskLayer("SurvivorsRogueSettleView.DelayOpen", show: false);
			}), (float)num, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			OpenView(EUiViewName.SurvivorsRogueSettleView, isMultipleView: false);
		}
	}

	protected override void OnExecute()
	{
	}

	protected override void OnFinish()
	{
	}

	protected override void OnDelete()
	{
	}

	public ResultView? GetViewInfo()
	{
		return Data.ResultView;
	}
}
