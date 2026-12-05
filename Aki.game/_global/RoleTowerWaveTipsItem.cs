using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerWaveTipsItem : GridProxyAbstract<RoleTowerWaveRecordData>
{
	private static class EChildType
	{
		public const int PnlWaveItem = 0;

		public const int TxtWave = 1;

		public const int TxtRewardTime = 2;

		public const int TxtUseTime = 3;

		public const int TxtWaveTime = 4;
	}

	private const float OldWaveAlpha = 0.4f;

	private LevelSequencePlayer? SequencePlayer;

	private Action? OnCloseFinished;

	public bool IsBound { get; set; }

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(OnSequenceFinish);
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	protected override void OnBeforeShow()
	{
		PlayStart();
	}

	public override void Refresh(RoleTowerWaveRecordData data, bool isSelected, int gridIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		Nullable floorById = RoleTowerConfig.Instance.GetFloorById(data.FloorId);
		object obj;
		if (!floorById.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleTowerFloor valueOrDefault = floorById.GetValueOrDefault();
			obj = valueOrDefault.FloorName;
		}
		string text = (string)obj;
		string item = (string.IsNullOrEmpty(text) ? "" : (ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? ""));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "RoleTowerFloorFinish", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		UUIText text2 = GetText(2);
		if (text2 != null)
		{
			bool flag = data.GainTime > 0;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(flag, ref val);
			text2.SetText(RoleTowerTimeUtil.FormatDeltaHud(data.GainTime), true);
		}
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			text3.SetText(RoleTowerTimeUtil.Format(data.RemainTime), true);
		}
	}

	public void SetNewest(bool isNewest)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetAlpha(isNewest ? 1f : 0.4f);
		}
	}

	private void PlayStart()
	{
		OnCloseFinished = null;
		SequencePlayer?.PlayLevelSequenceByName("Start");
	}

	public void PlayClose(Action onFinished)
	{
		OnCloseFinished = onFinished;
		if (SequencePlayer == null)
		{
			onFinished?.Invoke();
		}
		else
		{
			SequencePlayer.PlayLevelSequenceByName("Close");
		}
	}

	private void OnSequenceFinish(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			Action? onCloseFinished = OnCloseFinished;
			OnCloseFinished = null;
			onCloseFinished?.Invoke();
		}
	}

	public override object GetKey(RoleTowerWaveRecordData data, int displayIndex)
	{
		return displayIndex;
	}
}
