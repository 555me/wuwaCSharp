using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class DropCatchGameplayPauseView : UiViewBase
{
	private DropCatchGameplayProxy? Proxy;

	private GenericLayout<DropCatchPauseScoreItem, IScoreLevelItemData>? ScoreLevelLayout;

	public DropCatchGameplayPauseView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickExit)),
			(4, new Action(OnClickContinue)),
			(5, new Action(OnClickRestart))
		};
	}

	protected override void OnStart()
	{
		Proxy = OpenParam as DropCatchGameplayProxy;
		Proxy.PauseGameplay("PauseView");
		InitScoreLevelLayout();
		RefreshCurScore();
		RefreshRestartButtonVisible();
	}

	private void InitScoreLevelLayout()
	{
		List<float> list = Proxy?.GetGameplayViewModel()?.GetScoreLevels();
		if (list == null)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "获取关卡配置失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ScoreLevelLayout = new GenericLayout<DropCatchPauseScoreItem, IScoreLevelItemData>((UUILayoutBase)(object)GetVerticalLayout(1), () => new DropCatchPauseScoreItem());
		List<IScoreLevelItemData> list2 = new List<IScoreLevelItemData>();
		foreach (float item in list)
		{
			list2.Add(new IScoreLevelItemData
			{
				Score = item,
				IsFinish = (Proxy.GetCurScore() >= item)
			});
		}
		ScoreLevelLayout.RefreshByData(list2);
	}

	private void RefreshCurScore()
	{
		UUIArtText? artText = GetArtText(0);
		if (artText != null)
		{
			artText.SetText(Proxy.GetCurScore().ToString());
		}
	}

	private void OnClickExit()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Proxy?.GetGameplayConfig();
		if (val.HasValue)
		{
			DropCatchGameplay valueOrDefault = val.GetValueOrDefault();
			if (valueOrDefault.IsNeedSettle)
			{
				Proxy?.SettleGameplay(EDropCatchGameplaySettleReason.Exit);
				goto IL_005d;
			}
		}
		Proxy?.EndGameplay();
		goto IL_005d;
		IL_005d:
		CloseMe();
	}

	private void OnClickContinue()
	{
		CloseMe();
	}

	private void OnClickRestart()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Proxy?.StartGameplay(Proxy.GetCurGameplayId());
		CloseMe();
	}

	private void RefreshRestartButtonVisible()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Proxy?.GetGameplayConfig();
		if (val.HasValue)
		{
			UUIButtonComponent? button = GetButton(5);
			if (button != null)
			{
				UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
				DropCatchGameplay value = val.Value;
				val2.SetUIActive(!value.IsSpecial);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		Proxy?.ResumeGameplay("PauseView");
	}
}
