using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GameplayEnterView : UiViewBase
{
	private class EGameplayEnterViewCom
	{
		public const int InfoText = 0;

		public const int TitleText = 1;
	}

	protected TimerHandle? TimerId;

	public GameplayEnterView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, OnTextLanguageChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<string, string>(EEventName.TextLanguageChange, OnTextLanguageChange);
	}

	protected override void OnStart()
	{
		InitMain();
	}

	private void OnTextLanguageChange(string oldLang, string newLang)
	{
		InitMain();
	}

	private void InitMain()
	{
		if (OpenParam is GameplayEnterViewData gameplayEnterViewData)
		{
			string textById = TextConfig.Instance.GetTextById(gameplayEnterViewData.InfoId ?? "");
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(gameplayEnterViewData.TitleId ?? "");
			GetText(0).SetText(textById ?? "", true);
			GetText(1).SetText(configTextByKey, true);
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		DelayClose();
	}

	private void DelayClose()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			CloseView();
		}), 3000f, (Stat)null, (string)null, true, 1f);
	}

	private void CloseView()
	{
		TimerId = null;
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
			TimerId = null;
		}
	}
}
