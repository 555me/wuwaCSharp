using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ArtemisActivityCertificationView : UiViewBase
{
	private class EComponents
	{
		public const int FingerprintBtn = 0;

		public const int CircularProgressBar = 1;

		public const int ProgressText = 2;

		public const int PnlFixProgress = 3;

		public const int PnlPopupTip = 4;

		public const int ClickTipsText = 5;

		public const int WarningTipsText = 6;

		public const int FixedTipsText = 7;
	}

	private bool IsPlayFixedDone;

	private bool IsCanClickFingerprintBtn;

	private Action? FinishCallback;

	public ArtemisActivityCertificationView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIArtText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(StartVerification)) };
	}

	protected override void OnStart()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		}
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.ShowTextNew("Activity_ArtemisChatFixTips_1");
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			text2.ShowTextNew("Activity_ArtemisChatFixTips_2");
		}
		UUIText? text3 = GetText(7);
		if (text3 != null)
		{
			text3.ShowTextNew("Activity_ArtemisChatFixTips_3");
		}
		UUIArtText? artText = GetArtText(2);
		if (artText != null)
		{
			artText.SetText("100");
		}
	}

	protected override void OnAddEventListener()
	{
		UiViewSequence?.AddSequenceFinishEvent("Fix_Done_02", OnFixDone2End);
	}

	protected override void OnRemoveEventListener()
	{
		UiViewSequence.RemoveSequenceFinishEvent("Fix_Done_02", OnFixDone2End);
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Bottom_In")
		{
			IsCanClickFingerprintBtn = true;
		}
	}

	protected override void OnBeforeShow()
	{
		ArtemisActivityCertificationViewParams artemisActivityCertificationViewParams = OpenParam as ArtemisActivityCertificationViewParams;
		IsPlayFixedDone = artemisActivityCertificationViewParams?.IsPlayFixedDone ?? false;
		FinishCallback = artemisActivityCertificationViewParams?.Callback;
		IsCanClickFingerprintBtn = false;
		if (IsPlayFixedDone)
		{
			UiViewSequence?.PlaySequence("Fix_Done_02", blockClick: true);
		}
		else
		{
			UiViewSequence?.PlaySequence("Wanring", blockClick: true);
		}
	}

	private void StartVerification()
	{
		if (IsCanClickFingerprintBtn)
		{
			FinishCallback?.Invoke();
		}
	}

	private void OnFixDone2End(string _)
	{
		FinishCallback?.Invoke();
		CloseMe();
	}
}
