using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingWarningTips(UiViewInfo info) : UiTickViewBase(info)
{
	private class EComponentDefine
	{
		public const int SpriteBar = 0;

		public const int AddText = 1;

		public const int NumberItem = 2;
	}

	private const int ADD_VALUE = 20;

	protected UUIText AddText;

	protected UUISprite SpriteBar;

	protected int AddValue;

	protected float LastBarValue;

	protected float BarMaxValue;

	protected float TargetValue;

	private bool IsTick = true;

	private UiSequencePlayer SequencePlayer;

	private bool IsTextActive;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(GetItem(2));
		SequencePlayer.BindOnEndSequenceEvent(OnEndSequence);
		AddText = GetText(1);
		((UUIItem)AddText).SetUIActive(false);
		SpriteBar = GetSprite(0);
		FishingShipData shipData = FishingModel.Instance.GetShipData();
		LastBarValue = shipData.GetAttributeValue((EAttributeType)62);
		BarMaxValue = shipData.GetAttributeValue((EAttributeType)61);
		SpriteBar.SetFillAmount(LastBarValue / BarMaxValue);
	}

	private void OnEndSequence(string sequenceName)
	{
		if (sequenceName == "NumChange")
		{
			((UUIItem)AddText).SetUIActive(false);
			IsTextActive = false;
		}
	}

	protected override void OnAddEventListener()
	{
		FishingShipData shipData = FishingModel.Instance.GetShipData();
		shipData.AddAttributeListener((EAttributeType)62, OnAttributeChanged);
		shipData.AddAttributeListener((EAttributeType)61, OnAttributeMaxChanged);
	}

	protected override void OnRemoveEventListener()
	{
		FishingShipData shipData = FishingModel.Instance.GetShipData();
		shipData.RemoveAttributeListener((EAttributeType)62, OnAttributeChanged);
		shipData.RemoveAttributeListener((EAttributeType)61, OnAttributeMaxChanged);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer.Clear();
	}

	private void OnAttributeChanged(EAttributeType id, float newValue, float oldValue)
	{
		TargetValue = newValue;
		AddValue = (int)(newValue - oldValue);
		IsTick = true;
		HandleShowAddValue();
	}

	private void OnAttributeMaxChanged(EAttributeType id, float newValue, float oldValue)
	{
		BarMaxValue = newValue;
		HandleWarningBar(0f);
	}

	protected override void OnTick(float delta)
	{
		if (IsTick)
		{
			HandleWarningBar(delta);
			if (LastBarValue == TargetValue)
			{
				IsTick = false;
			}
		}
	}

	protected void HandleWarningBar(float delta)
	{
		double num = (double)(20f * delta) * TimeUtil.Instance.Millisecond;
		LastBarValue = (float)MathUtils.Instance.Clamp((double)LastBarValue + num, (double)LastBarValue, (double)TargetValue);
		SpriteBar.SetFillAmount(LastBarValue / BarMaxValue);
	}

	protected void HandleShowAddValue()
	{
		if (AddValue > 1)
		{
			if (!IsTextActive)
			{
				((UUIItem)AddText).SetUIActive(true);
				IsTextActive = true;
				AddText.SetText("+" + AddValue, true);
				SequencePlayer.PlaySequence("NumChange");
			}
			else
			{
				AddText.SetText("+" + AddValue, true);
				SequencePlayer.ReplaySequence("NumChange");
			}
		}
	}
}
