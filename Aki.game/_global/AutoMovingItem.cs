using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AutoMovingItem : UiPanelBase
{
	private const int CLOSE_ANIM_TIME = 300;

	private TimerHandle? CloseAnimTimer;

	[StaticVariableRuleIgnore]
	private static readonly Stat CloseAnimTimerStat = Stat.Create("AutoMovingItemCloseAnim", "", "");

	private float LastPercent = -1f;

	private bool TargetVisible;

	protected BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InitTweenAnim(3);
		InitTweenAnim(1);
		InitTweenAnim(2);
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
				StopTweenAnim(2);
				PlayTweenAnim(3);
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
		StopTweenAnim(3);
		PlayTweenAnim(2);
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

	public void SetPercent(float percent)
	{
		if (percent != LastPercent)
		{
			GetSprite(0).SetFillAmount(percent);
			if (percent == 1f)
			{
				SetChangeColor(changeColor: true);
				PlayTweenAnim(1);
			}
			else if (LastPercent == 1f)
			{
				SetChangeColor(changeColor: false);
			}
			LastPercent = percent;
		}
	}

	public void SetChangeColor(bool changeColor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(0);
		bool flag = changeColor;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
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
