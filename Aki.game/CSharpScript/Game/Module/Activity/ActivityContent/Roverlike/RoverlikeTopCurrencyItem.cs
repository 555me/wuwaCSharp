using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeTopCurrencyItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnCurrency = 0;

		public const int TxtNum = 1;

		public const int TxtAddNum = 2;

		public const int TexIcon = 3;
	}

	private int TempCurrencyCount;

	private int CurrencyItemId;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnCurrencyClick));
		BtnBindInfo = list2;
	}

	public void SetBtnEnable(bool bEnable)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(bEnable);
		}
	}

	private void Refresh(bool emitAnim = false)
	{
		int gold = RoverlikeModel.Instance.Gold;
		GetText(1).SetText(gold.ToString(), true);
		if (emitAnim)
		{
			ShowAddNumAnim(gold - TempCurrencyCount);
		}
		TempCurrencyCount = gold;
	}

	private void ShowAddNumAnim(int delta)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (delta != 0)
		{
			UUIText text = GetText(2);
			text.SetText((delta > 0) ? $"+{delta}" : delta.ToString(), true);
			bool flag = delta < 0;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
			((UUIItem)text).SetUIActive(true);
			LevelSequencePlayer?.PlayOrReplaySequenceByName("Up");
		}
	}

	private void OnAddNumAnimFinish(string sequenceName)
	{
		if (!(sequenceName != "Up"))
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
	}

	private void OnCurrencyChange(int itemId)
	{
		RoverlikeModel instance = RoverlikeModel.Instance;
		if (instance.InstanceData != null && itemId == instance.GoldItemId)
		{
			Refresh(emitAnim: true);
		}
	}

	private void OnBtnCurrencyClick()
	{
		ItemController.Instance.OpenItemTipsByItemId(CurrencyItemId);
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		LevelSequencePlayer.BindSequenceCloseEvent(OnAddNumAnimFinish);
		InitCurrency();
	}

	public void InitCurrency()
	{
		RoverlikeModel instance = RoverlikeModel.Instance;
		CurrencyItemId = instance.GoldItemId.GetValueOrDefault();
		if (CurrencyItemId != 0)
		{
			SetItemIcon(GetTexture(3), CurrencyItemId);
		}
		((UUIItem)GetText(2)).SetUIActive(false);
		Refresh();
	}

	public void BeginShow()
	{
		Refresh();
		EventSystem.Instance.Add<int>(EEventName.OnPlayerCurrencyChange, OnCurrencyChange);
	}

	public void BeginHide()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnPlayerCurrencyChange, OnCurrencyChange);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}
}
