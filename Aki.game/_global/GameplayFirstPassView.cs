using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GameplayFirstPassView : UiViewBase
{
	private class EGameplayFirstPassViewCom
	{
		public const int InfoText = 0;

		public const int TitleText = 1;
	}

	protected TimerHandle? TimerId;

	public GameplayFirstPassView(UiViewInfo viewInfo)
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

	protected override void OnStart()
	{
		if (OpenParam is GameplayFirstPassViewData gameplayFirstPassViewData)
		{
			string textById = TextConfig.Instance.GetTextById(gameplayFirstPassViewData.InfoId ?? "");
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(gameplayFirstPassViewData.TitleId ?? "");
			InitMain(textById, configTextByKey);
		}
	}

	private void InitMain(string? info, string title)
	{
		GetText(0).SetText(info ?? "", true);
		GetText(1).SetText(title, true);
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
			if (TimerSystem.GameplayTimeInstance.Has(TimerId))
			{
				TimerSystem.GameplayTimeInstance.Remove(TimerId);
			}
			TimerId = null;
		}
	}
}
