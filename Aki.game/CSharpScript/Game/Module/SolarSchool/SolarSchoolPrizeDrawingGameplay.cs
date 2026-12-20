using System;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolPrizeDrawingGameplay : SolarSchoolGameplayBase, ISolarSchoolPrizeDrawingViewHandler
{
	private static class GameplayState
	{
		public const string OpenView = "OpenView";
	}

	private SolarSchoolPrizeDrawingView? View;

	protected override void OnGameplayStart()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable prizeActivityById = SolarSchoolConfig.Instance.GetPrizeActivityById(GameplayId);
		if (prizeActivityById.HasValue)
		{
			PrizeActivity value = prizeActivityById.Value;
			if (value.AwardsAmount > 0)
			{
				SolarSchoolPrizeDrawingCenter.Instance.SetCurrentActivityId(GameplayId);
				AddState("OpenView", EnterOpenView);
				return;
			}
		}
		Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 一番赏奖池为空，无法开启", new ReadOnlySpan<(string, object)>(("kujiId", (object)GameplayId)));
		MarkFailed();
	}

	protected override void OnGameplayEnd()
	{
		CloseView();
	}

	private void EnterOpenView()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolPrizeDrawingView, this);
	}

	public void OnViewReady(SolarSchoolPrizeDrawingView view)
	{
		View = view;
		FinishActionEarly();
	}

	public void OnViewClosed()
	{
		View = null;
		FinishGameplay();
	}

	private void CloseView()
	{
		if (View == null)
		{
			CloseOpeningView(EUiViewName.SolarSchoolPrizeDrawingView);
			return;
		}
		SolarSchoolPrizeDrawingView? view = View;
		View = null;
		view.CloseMe();
	}
}
