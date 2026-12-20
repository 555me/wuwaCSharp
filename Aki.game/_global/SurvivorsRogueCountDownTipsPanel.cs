using System;
using System.Collections.Generic;
using UnrealEngine;

public class SurvivorsRogueCountDownTipsPanel : SurvivorsRogueTipsPanelBase
{
	private static class EComponentDefine
	{
		public const int BgTexture = 0;

		public const int TipsText = 1;

		public const int CountDownText = 2;

		public const int ChangeText = 3;

		public const int ParentPanel = 4;
	}

	private const int ONE_HUNDRED = 100;

	private const int ELAPSED_ANCHOR_OFFSET_Y = -30;

	private const int COUNT_DOWN_ANCHOR_OFFSET_Y = -100;

	private float RemainTime;

	private float ElapsedTime;

	private UUIText TitleText;

	private UUIArtText CountDownText;

	private UUIItem ParentPanel;

	private bool NeedTick;

	private bool TickEnabled;

	private bool EndlessWave;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIArtText)),
			(3, typeof(UUIArtText)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		base.OnStart();
		TitleText = GetText(1);
		((UUIItem)TitleText).SetUIActive(false);
		CountDownText = GetArtText(2);
		ParentPanel = GetItem(4);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("TextData_NumB1");
		ResourceSystem.Instance.LoadAsync<ULGUIArtTextData>(resourcePath, (Action<ULGUIArtTextData, string>)((ULGUIArtTextData? artTextData, string pathArg) =>
		{
			if (artTextData == null || !((UnrealObject)artTextData).IsValid())
			{
				Log.Instance.Error((ELogModule)209, (ELogAuthor)80, "SurvivorsRogueCountDownTipsPanel找不到artTextData: TextData_NumB1", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				CountDownText.SetArtTextData(artTextData);
			}
		}), (EResourceLoadPriority)100, MemoryTag);
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		TickEnabled = true;
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		TickEnabled = false;
	}

	public override void ShowTips()
	{
		Show();
		SequencePlayer.StopPlayingSequence();
		SequencePlayer.PlayLevelSequenceByName("Start01");
	}

	public void InitCountDown(float remainTime, bool endlessWave)
	{
		RemainTime = remainTime;
		ElapsedTime = 0f;
		NeedTick = true;
		EndlessWave = endlessWave;
		ParentPanel.SetAnchorOffsetY((float)(endlessWave ? (-30) : (-100)));
		TitleText.SetText("", true);
	}

	public void OnTick(float delta)
	{
		if (TickEnabled && NeedTick)
		{
			if (EndlessWave)
			{
				TickEndlessWave(delta);
			}
			else
			{
				TickNormalWave(delta);
			}
		}
	}

	private void TickEndlessWave(float delta)
	{
		ElapsedTime += delta * (float)TimeUtil.Instance.Millisecond;
		float elapsedTime = ElapsedTime;
		int num = (int)Math.Floor((double)elapsedTime / TimeUtil.Instance.Minute);
		string text = ((num < 10) ? ("0" + num) : num.ToString());
		int num2 = (int)Math.Floor((double)elapsedTime % TimeUtil.Instance.Minute);
		string text2 = ((num2 < 10) ? ("0" + num2) : num2.ToString());
		int num3 = (int)Math.Floor(((double)elapsedTime - Math.Floor(elapsedTime)) * 100.0);
		string text3 = ((num3 < 10) ? ("0" + num3) : num3.ToString());
		CountDownText.SetText(text + ":" + text2 + ":" + text3);
	}

	private void TickNormalWave(float delta)
	{
		if (RemainTime <= 0f)
		{
			CountDownText.SetText("0s");
			NeedTick = false;
		}
		else
		{
			CountDownText.SetText((int)RemainTime + "s");
			RemainTime -= delta * (float)TimeUtil.Instance.Millisecond;
		}
	}
}
