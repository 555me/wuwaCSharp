using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DiceGameLevelUpView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		ArtTxtNum
	}

	private DiceGameLevelUpViewData? Data;

	private string StartSequenceName = string.Empty;

	private bool IsStartSequenceDone;

	private bool IsShowFlowDone;

	private bool IsReplaying;

	private bool IsClosing;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIArtText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		StartSequenceName = UiViewSequence.StartSequenceName.ToString();
		UiViewSequence.AddSequenceFinishEvent(StartSequenceName, OnStartSequenceFinished);
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		Data = OpenParam as DiceGameLevelUpViewData;
		RefreshLevel();
	}

	protected override void OnAfterShow()
	{
		IsShowFlowDone = true;
		if (!UiViewSequence.HasSequenceNameInPlaying(StartSequenceName))
		{
			IsStartSequenceDone = true;
		}
		TryCloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		Data = null;
		OpenParam = null;
	}

	internal bool TryReplay(int bpLevel)
	{
		if (Data == null || IsClosing || WaitToDestroy || IsDestroyOrDestroying || IsHideOrHiding)
		{
			return false;
		}
		Data.BpLevel = bpLevel;
		RefreshLevel();
		if (!IsShowFlowDone && !UiViewSequence.HasSequenceNameInPlaying(StartSequenceName))
		{
			return true;
		}
		IsStartSequenceDone = false;
		IsReplaying = true;
		UiViewSequence.PlayOrReplaySequenceByName(StartSequenceName);
		IsReplaying = false;
		return true;
	}

	private void RefreshLevel()
	{
		if (Data != null)
		{
			UUIArtText? artText = GetArtText(0);
			if (artText != null)
			{
				artText.SetText(Data.BpLevel.ToString());
			}
		}
	}

	private void OnStartSequenceFinished(string _)
	{
		if (!IsReplaying)
		{
			IsStartSequenceDone = true;
			TryCloseMe();
		}
	}

	private void TryCloseMe()
	{
		if (!IsClosing && IsStartSequenceDone && IsShowFlowDone)
		{
			IsClosing = true;
			CloseMe();
		}
	}
}
