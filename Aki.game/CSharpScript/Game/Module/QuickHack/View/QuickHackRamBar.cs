using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack.View;

public class QuickHackRamBar
{
	private bool IsInit;

	private int Current;

	private int Max;

	private int Used;

	private int Selected;

	private UUISprite? DarkBlueSprite;

	private UUISprite? BlueSprite;

	private UUISprite? RedSpriteA;

	private UUISprite? RedSpriteB;

	private UUIItem? RamItem;

	private UCurveFloat? SelectedCurve;

	private float SelectedRamFrameInterval;

	private bool IsPlayingRamSelected;

	private float PlayingRamSelectedDuration;

	private bool IsPlayingReduceRam;

	private int PlayingReduceRamIndex = -1;

	private int PlayingReduceRamSize;

	private readonly List<ULGUIPlayTweenComponent> RamItemAnimList = new List<ULGUIPlayTweenComponent>();

	private ULGUIPlayTween? CallbackTween;

	private FLGUIDelegateHandleWrapper? Wrapper;

	public void Init(UUISprite darkBlueSprite, UUISprite blueSprite, UUISprite redSpriteA, UUISprite redSpriteB, UUIItem ramItem, UCurveFloat? selectedCurve)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		IsInit = true;
		DarkBlueSprite = darkBlueSprite;
		BlueSprite = blueSprite;
		RedSpriteA = redSpriteA;
		RedSpriteB = redSpriteB;
		RamItem = ramItem;
		if (selectedCurve != null && ((UnrealObject)selectedCurve).IsValid())
		{
			SelectedRamFrameInterval = 16f;
			SelectedCurve = selectedCurve;
		}
		TArray<UActorComponent> val = ((UActorComponent)ramItem).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			List<ULGUIPlayTweenComponent> ramItemAnimList = RamItemAnimList;
			UActorComponent val2 = val.Get(i);
			ramItemAnimList.Add((ULGUIPlayTweenComponent)(object)((val2 is ULGUIPlayTweenComponent) ? val2 : null));
		}
		if (RamItemAnimList.Count > 0)
		{
			ULGUIPlayTween playTween = RamItemAnimList[0].GetPlayTween();
			if (playTween != null)
			{
				FLGUIPlayTweenCompleteDynamicDelegate val3 = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)new Action(NextReduceRamAnim));
				Wrapper = playTween.RegisterOnComplete(ref val3);
				CallbackTween = playTween;
			}
		}
	}

	public void Clear()
	{
		IsInit = false;
		Current = 0;
		Max = 0;
		Used = 0;
		Selected = 0;
		DarkBlueSprite = null;
		BlueSprite = null;
		RedSpriteA = null;
		RedSpriteB = null;
		RamItem = null;
		PlayingReduceRamSize = 0;
		SelectedCurve = null;
		SelectedRamFrameInterval = 0f;
		IsPlayingRamSelected = false;
		PlayingRamSelectedDuration = 0f;
		PlayingReduceRamIndex = -1;
		PlayingReduceRamSize = 0;
		foreach (ULGUIPlayTweenComponent ramItemAnim in RamItemAnimList)
		{
			ramItemAnim.Stop();
		}
		RamItemAnimList.Clear();
		if (CallbackTween != null && (UnrealScriptStructProxy)(object)Wrapper != (UnrealScriptStructProxy)null)
		{
			CallbackTween.UnregisterOnComplete(ref Wrapper);
		}
		CallbackTween = null;
		Wrapper = null;
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(NextReduceRamAnim));
	}

	public void TickRamBar(float delta)
	{
		if (IsInit && IsPlayingRamSelected)
		{
			UCurveFloat? selectedCurve = SelectedCurve;
			if (selectedCurve != null && ((UnrealObject)selectedCurve).IsValid() && !(SelectedRamFrameInterval <= 0f))
			{
				float num = PlayingRamSelectedDuration / SelectedRamFrameInterval % 34f;
				float floatValue = SelectedCurve.GetFloatValue(num);
				float anchorOffsetY = MathUtils.Instance.RangeClamp(floatValue, 0f, 1f, 0f, 6f);
				((UUIItem)BlueSprite).SetAnchorOffsetY(anchorOffsetY);
				PlayingRamSelectedDuration += delta;
			}
		}
	}

	public void RefreshRam(int current, int max, bool playReduceAnim = false)
	{
		if (IsInit && current >= 0 && max >= 0 && current <= max && (Current != current || Max != max))
		{
			int reduceSize = ((current < Current) ? (Current - current) : 0);
			Current = current;
			Max = max;
			Used = ((Max > Current) ? (Max - Current) : 0);
			RefreshAllRamView(playReduceAnim, reduceSize);
		}
	}

	public void SelectRam(int value)
	{
		if (IsInit && Selected != value)
		{
			Selected = value;
			RefreshEnableRamView();
			if (value > 0)
			{
				StartRamSelectedAnim();
			}
			else
			{
				StopRamSelectedAnim();
			}
		}
	}

	private void RefreshEnableRamView()
	{
		float leftX = GetLeftX();
		int num = ((Current > Selected) ? (Current - Selected) : 0);
		UpdateItem((UUIItem)(object)DarkBlueSprite, leftX, 0, num);
		UpdateItem((UUIItem)(object)BlueSprite, leftX, num, Selected);
	}

	private void RefreshAllRamView(bool playReduceAnim = false, int reduceSize = 0)
	{
		float leftX = GetLeftX();
		int num = ((Current > Selected) ? (Current - Selected) : 0);
		UpdateItem((UUIItem)(object)DarkBlueSprite, leftX, 0, num);
		UpdateItem((UUIItem)(object)BlueSprite, leftX, num, Selected);
		if (playReduceAnim && reduceSize > 0)
		{
			StartReduceRamAnim(reduceSize);
			return;
		}
		if (IsPlayingReduceRam)
		{
			int num2 = PlayingReduceRamIndex - Current;
			if (num2 >= 0)
			{
				UpdateItem((UUIItem)(object)RedSpriteA, leftX, Current, num2);
				return;
			}
			foreach (ULGUIPlayTweenComponent ramItemAnim in RamItemAnimList)
			{
				ramItemAnim.Stop();
			}
		}
		StopReduceRamAnim();
	}

	private void StartRamSelectedAnim()
	{
		if (!IsPlayingRamSelected)
		{
			IsPlayingRamSelected = true;
			((UUIItem)BlueSprite).SetAnchorOffsetY(0f);
			PlayingRamSelectedDuration = 0f;
		}
	}

	private void StopRamSelectedAnim()
	{
		if (IsPlayingRamSelected)
		{
			IsPlayingRamSelected = false;
		}
	}

	private void StartReduceRamAnim(int reduceSize)
	{
		if (IsPlayingReduceRam)
		{
			PlayingReduceRamSize += reduceSize;
			int num = PlayingReduceRamIndex - Current;
			if (num >= 0)
			{
				UpdateItem((UUIItem)(object)RedSpriteA, GetLeftX(), Current, num);
			}
		}
		else
		{
			IsPlayingReduceRam = true;
			((UUIItem)RedSpriteA).SetUIActive(true);
			RamItem.SetUIActive(true);
			PlayingReduceRamIndex = Current + reduceSize - 1;
			PlayingReduceRamSize += reduceSize;
			NextReduceRamAnim();
		}
	}

	private void NextReduceRamAnim()
	{
		if (!IsInit || !IsPlayingReduceRam)
		{
			return;
		}
		if (PlayingReduceRamSize <= 0)
		{
			StopReduceRamAnim();
			return;
		}
		int num = PlayingReduceRamIndex - Current;
		if (num < 0)
		{
			StopReduceRamAnim();
			return;
		}
		PlayingReduceRamIndex--;
		PlayingReduceRamSize--;
		float leftX = GetLeftX();
		UpdateItem((UUIItem)(object)RedSpriteA, leftX, Current, num);
		int num2 = Current + num;
		UpdateItem(RamItem, leftX, num2, 1, updateWidth: false);
		foreach (ULGUIPlayTweenComponent ramItemAnim in RamItemAnimList)
		{
			ramItemAnim.Play();
		}
		int size = Used - num - 1;
		UpdateItem((UUIItem)(object)RedSpriteB, leftX, num2 + 1, size);
	}

	private void StopReduceRamAnim()
	{
		IsPlayingReduceRam = false;
		UpdateItem((UUIItem)(object)RedSpriteB, GetLeftX(), Current, Used);
		((UUIItem)RedSpriteA).SetUIActive(false);
		RamItem.SetUIActive(false);
		PlayingReduceRamIndex = -1;
		PlayingReduceRamSize = 0;
	}

	private float GetLeftX()
	{
		return (0f - (float)Max / 2f) * 28f;
	}

	private void UpdateItem(UUIItem item, float startX, int preSize, int size, bool updateWidth = true)
	{
		float num = size * 28;
		float anchorOffsetX = startX + (float)(preSize * 28) + num / 2f;
		item.SetAnchorOffsetX(anchorOffsetX);
		if (updateWidth)
		{
			item.SetWidth(num);
		}
	}
}
