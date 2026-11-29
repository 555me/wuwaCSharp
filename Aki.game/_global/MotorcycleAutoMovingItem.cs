using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleAutoMovingItem : UiPanelBase
{
	private const int CLOSE_ANIM_TIME = 300;

	private TimerHandle? CloseAnimTimer;

	[StaticVariableRuleIgnore]
	private static readonly Stat CloseAnimTimerStat = Stat.Create("MotorcycleAutoMovingItemCloseAnim", "", "");

	private float LastPercentNitrogen = -1f;

	private float LastPercentAccelerator = -1f;

	private bool TargetVisible;

	private bool ChangeColorNitrogen;

	private bool ChangeColorAccelerator;

	private UUISprite? NitrogenIconSprite;

	private UUISprite? AcceleratorIconSprite;

	private bool IsNitrogen;

	protected BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InitTweenAnim(6);
		InitTweenAnim(4);
		InitTweenAnim(5);
		NitrogenIconSprite = GetSprite(3);
		AcceleratorIconSprite = GetSprite(1);
	}

	protected override void OnBeforeDestroy()
	{
		DestroyCloseAnimTimer();
		base.OnBeforeDestroy();
	}

	public void SetVisible(bool bVisible)
	{
		if (TargetVisible != bVisible)
		{
			TargetVisible = bVisible;
			if (bVisible)
			{
				SetActive(visibility: true);
				StopTweenAnim(5);
				PlayTweenAnim(6);
			}
			else
			{
				PlayCloseAnim();
			}
		}
	}

	private void PlayCloseAnim()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		StopTweenAnim(6);
		PlayTweenAnim(5);
		DestroyCloseAnimTimer();
		CloseAnimTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			CloseAnimTimer = null;
			if (!TargetVisible)
			{
				SetActive(visibility: false);
			}
		}), 300f, CloseAnimTimerStat, (string)null, true, 1f);
	}

	private void DestroyCloseAnimTimer()
	{
		if (CloseAnimTimer != null)
		{
			TimerSystem.Instance.Remove(CloseAnimTimer);
			CloseAnimTimer = null;
		}
	}

	public void SetPercentNitrogen(float percent)
	{
		if (percent != LastPercentNitrogen)
		{
			NitrogenIconSprite.SetFillAmount(percent);
			if (percent == 1f)
			{
				SetChangeColorNitrogen(changeColor: true);
				PlayTweenAnim(4);
			}
			else if (LastPercentNitrogen == 1f)
			{
				SetChangeColorNitrogen(changeColor: false);
			}
			LastPercentNitrogen = percent;
		}
	}

	public void SetPercentAccelerator(float percent)
	{
		if (percent != LastPercentAccelerator)
		{
			AcceleratorIconSprite.SetFillAmount(percent);
			if (percent == 1f)
			{
				SetChangeColorAccelerator(changeColor: true);
				PlayTweenAnim(4);
			}
			else if (LastPercentAccelerator == 1f)
			{
				SetChangeColorAccelerator(changeColor: false);
			}
			LastPercentAccelerator = percent;
		}
	}

	public void SetChangeColorNitrogen(bool changeColor)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (ChangeColorNitrogen != changeColor)
		{
			ChangeColorNitrogen = changeColor;
			UUISprite? nitrogenIconSprite = NitrogenIconSprite;
			bool flag = changeColor;
			Nullable val = ((UUIItem)NitrogenIconSprite).changeColor;
			((UUIItem)nitrogenIconSprite).SetChangeColor(flag, ref val);
		}
	}

	public void SetChangeColorAccelerator(bool changeColor)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (ChangeColorAccelerator != changeColor)
		{
			ChangeColorAccelerator = changeColor;
			UUISprite? acceleratorIconSprite = AcceleratorIconSprite;
			bool flag = changeColor;
			Nullable val = ((UUIItem)AcceleratorIconSprite).changeColor;
			((UUIItem)acceleratorIconSprite).SetChangeColor(flag, ref val);
		}
	}

	public void SetNitrogen(bool isNitrogen)
	{
		if (IsNitrogen != isNitrogen)
		{
			IsNitrogen = isNitrogen;
			GetItem(0).SetUIActive(!isNitrogen);
			GetItem(2).SetUIActive(isNitrogen);
		}
	}

	public bool GetTargetVisible()
	{
		return TargetVisible;
	}

	protected void InitTweenAnim(int componentType)
	{
		TweenAnimPlayer.InitTweenAnim(componentType, GetItem(componentType));
	}

	protected void PlayTweenAnim(int componentType)
	{
		TweenAnimPlayer.PlayTweenAnim(componentType);
	}

	protected void StopTweenAnim(int componentType)
	{
		TweenAnimPlayer.StopTweenAnim(componentType);
	}
}
