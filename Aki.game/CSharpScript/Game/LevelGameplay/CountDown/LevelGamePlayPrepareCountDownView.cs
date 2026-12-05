using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.CountDown;

public class LevelGamePlayPrepareCountDownView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EViewComponent
	{
		public const int NumText = 0;

		public const int NumText2 = 1;

		public const int CustomText = 2;
	}

	private int CountDownNum = 3;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUIArtText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ILevelGamePlayPrepareCountDownViewParams levelGamePlayPrepareCountDownViewParams = OpenParam as ILevelGamePlayPrepareCountDownViewParams;
		CountDownNum = levelGamePlayPrepareCountDownViewParams.CountDownNum;
		SetNumText();
		if (levelGamePlayPrepareCountDownViewParams != null && levelGamePlayPrepareCountDownViewParams.TidText != null)
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(levelGamePlayPrepareCountDownViewParams.TidText);
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(configTextByKey, true);
			}
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName("Start01");
		AudioSystem.Instance.PostEvent("play_ui_fx_com_count_number");
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (!(sequenceName == "Start01"))
		{
			if (sequenceName == "Start02")
			{
				CloseMe();
			}
			return;
		}
		CountDownNum--;
		if (CountDownNum > 0)
		{
			SetNumText();
			LevelSequencePlayer?.PlayLevelSequenceByName("Start01");
			AudioSystem.Instance.PostEvent("play_ui_fx_com_count_number");
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.LevelGamePlayPrepareCountDownEnd);
			LevelSequencePlayer?.PlayLevelSequenceByName("Start02");
			AudioSystem.Instance.PostEvent("play_ui_fx_com_count_start");
		}
	}

	private void SetNumText()
	{
		UUIArtText? artText = GetArtText(0);
		if (artText != null)
		{
			artText.SetText(CountDownNum.ToString());
		}
		UUIArtText? artText2 = GetArtText(1);
		if (artText2 != null)
		{
			artText2.SetText(CountDownNum.ToString());
		}
	}
}
