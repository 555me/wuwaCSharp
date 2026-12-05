using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class LevelItem : AutoAttachItem<SpringLevelData>
{
	private SpringLevelData? Data;

	public Action<int>? ClickCallback;

	public Action<int, LevelItem>? SelectCallback;

	public Func<int, bool>? GetIsSelectLevel;

	private bool IsLock = true;

	private LevelSequencePlayer? SeqPlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnButtonClick)) };
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnRefreshItem(SpringLevelData? data)
	{
		if (data != null)
		{
			Data = data;
			RefreshPerformance();
		}
	}

	public void RefreshPerformance()
	{
		SpringLevelData data = Data;
		int atmosphereLevel = SpringManorModel.Instance.GetAtmosphereLevel();
		bool isLock = data.Level > atmosphereLevel;
		SetIsLock(isLock);
		UUIText selectText = GetSelectText();
		if (selectText != null)
		{
			selectText.SetText(data.Level.ToString(), true);
		}
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		bool flag = data.Level >= SpringManorModel.Instance.GetMaxLevel();
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		UUISprite sprite = GetSprite(10);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!flag);
		}
		if (!flag)
		{
			int atmosphere = SpringManorModel.Instance.ActivityData.GetAtmosphere();
			int num = MathUtils.Instance.Clamp((atmosphere - data.ExpLevel) / data.ExpNext, 0, 1);
			sprite.SetFillAmount((float)num);
		}
		bool? flag2 = SpringManorModel.Instance?.ActivityData.IsLevelCanReceive(data.Level);
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(flag2 == true);
		}
		bool flag3 = GetIsSelectLevel?.Invoke(data.Level) ?? false;
		SeqPlayer?.PlayOrReplaySequenceByName(flag3 ? "NorToSle" : "SleToNor");
		SeqPlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
	}

	public void PlaySequence(string seqName)
	{
		SeqPlayer?.StopPlayingSequence();
		SeqPlayer?.PlayOrReplaySequenceByName(seqName);
	}

	public override void OnSelect()
	{
		if (SelectCallback != null && Data != null)
		{
			SelectCallback(Data.Level, this);
		}
	}

	protected override void OnUnSelect()
	{
	}

	protected override void OnMoveItem()
	{
	}

	private void SetIsLock(bool isLock)
	{
		IsLock = isLock;
		GetItem(2).SetUIActive(!isLock);
		GetItem(4).SetUIActive(isLock);
		((UUIItem)GetText(7)).SetUIActive(!isLock);
		((UUIItem)GetText(8)).SetUIActive(isLock);
		GetItem(3).SetUIActive(!isLock);
		GetItem(5).SetUIActive(isLock);
	}

	private UUIText GetSelectText()
	{
		if (IsLock)
		{
			return GetText(8);
		}
		return GetText(7);
	}

	private void OnButtonClick()
	{
		if (ClickCallback != null && Data != null)
		{
			ClickCallback(Data.Level);
		}
	}

	public LevelItem()
		: base((AActor?)null)
	{
	}
}
