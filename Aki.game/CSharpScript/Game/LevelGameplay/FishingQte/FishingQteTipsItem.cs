using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteTipsItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTips = 0;
	}

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected EFishingTipsType InProgressType;

	protected Action? SequenceCallback;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	protected override void OnBeforeShow()
	{
	}

	protected override void OnBeforeHide()
	{
		InProgressType = EFishingTipsType.None;
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	private void ShowTips(string sequenceName)
	{
		if (LevelSequencePlayer.GetCurrentSequence() == sequenceName)
		{
			LevelSequencePlayer.ReplaySequenceByKey(sequenceName);
		}
		else
		{
			LevelSequencePlayer.StopPlayingSequence();
			LevelSequencePlayer.PlayLevelSequenceByName(sequenceName);
		}
		SetActive(visibility: true);
	}

	private void OnSequenceClose(string sequenceName)
	{
		EFishingTipsType eFishingTipsType = EFishingTipsType.None;
		switch (sequenceName)
		{
		case "Fail":
			eFishingTipsType = EFishingTipsType.Miss;
			break;
		case "QteSuccess":
			eFishingTipsType = EFishingTipsType.QteOn;
			break;
		case "Success":
			eFishingTipsType = EFishingTipsType.GetFish;
			break;
		}
		if (eFishingTipsType == InProgressType)
		{
			SequenceCallback?.Invoke();
			SequenceCallback = null;
			SetActive(visibility: false);
		}
	}

	public void ShowTip(EFishingTipsType tipsType, string extraParam, Action? callback = null)
	{
		string sequenceName = "Success";
		switch (tipsType)
		{
		case EFishingTipsType.Miss:
			SetTipMiss();
			sequenceName = "Fail";
			break;
		case EFishingTipsType.QteOn:
			SetTipSuccess();
			sequenceName = "QteSuccess";
			break;
		case EFishingTipsType.GetFish:
			SetTipGetFish(extraParam);
			sequenceName = "Success";
			break;
		}
		if (SequenceCallback != null)
		{
			SequenceCallback?.Invoke();
		}
		SequenceCallback = callback;
		InProgressType = tipsType;
		ShowTips(sequenceName);
	}

	private void SetTipMiss()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "Fishing_QTE_Miss");
	}

	private void SetTipSuccess()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "Fishing_QTE_Success");
	}

	private void SetTipGetFish(string count)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "Fishing_QTE_Catch", new _003C_003Ez__ReadOnlySingleElementList<object>(count));
	}
}
