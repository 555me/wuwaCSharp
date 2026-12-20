using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi.Views;
using UnrealEngine;

public class LawlessZoneInvisibeUnit : HudUnitBase
{
	private enum EChildType
	{
		BarSprite,
		NodeItem,
		AniStart,
		AniTrans,
		AniOut,
		AniWarning
	}

	private const float MAX_DELTA_TIME = 200f;

	private const float MIN_DELTA_OFFSET = 0.5f;

	private const float MAX_POS_OFFSET = 500f;

	private const float OFFSET_X = 250f;

	private bool TagVisible;

	private bool IsWarnAnimPlaying;

	private bool IsOutAnimPlaying;

	private TimerHandle? OutAnimTimer;

	private float OffsetX;

	private float OffsetY;

	private float SpeedX;

	private float SpeedY;

	private bool IsInitPos;

	private SpecialEnergyBarPercentMachinePro PercentMachine = new SpecialEnergyBarPercentMachinePro();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		for (int i = 2; i <= 5; i++)
		{
			InitTweenAnim(i);
		}
		PercentMachine.Init(1f);
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(1f);
		}
	}

	protected override void OnBeforeDestroy()
	{
		TagVisible = false;
		RefreshWarnAnim();
		DestroyOutAnimTimer();
	}

	public void SetProgress(float percent)
	{
		PercentMachine.SetTargetPercent(percent);
		if (TagVisible)
		{
			RefreshWarnAnim();
		}
		else if (PercentMachine.GetTargetPercent() >= 1f)
		{
			StopStartAnim();
			StopTransAnim();
			PlayOutAnim();
			RefreshVisible();
		}
	}

	public void SetTagVisible(bool visible)
	{
		TagVisible = visible;
		if (TagVisible)
		{
			StopOutAnim();
			StopTransAnim();
			PlayStartAnim();
			RefreshWarnAnim();
		}
		else
		{
			RefreshWarnAnim();
			if (PercentMachine.GetTargetPercent() >= 1f)
			{
				StopStartAnim();
				StopTransAnim();
				PlayOutAnim();
			}
			else
			{
				StopStartAnim();
				StopOutAnim();
				PlayTransAnim();
			}
		}
		RefreshVisible();
	}

	private void RefreshVisible()
	{
		SetVisible(TagVisible || PercentMachine.GetTargetPercent() < 1f || IsOutAnimPlaying);
	}

	public void RefreshTargetPosition(float delta, Vector2D screenPos)
	{
		float num = (float)screenPos.X;
		float num2 = (float)screenPos.Y;
		if (!IsInitPos || Math.Abs(num - OffsetX) > 500f || Math.Abs(num2 - OffsetY) > 500f)
		{
			IsInitPos = true;
			OffsetX = num;
			OffsetY = num2;
			SetAnchorOffset(OffsetX + 250f, OffsetY);
			return;
		}
		SpeedX = GetSpeed(delta, num, OffsetX, SpeedX);
		SpeedY = GetSpeed(delta, num2, OffsetY, SpeedY);
		float num3 = SpeedX * delta;
		float num4 = SpeedY * delta;
		if (!(num3 < 0.5f) || !(num3 > -0.5f) || !(num4 < 0.5f) || !(num4 > -0.5f))
		{
			OffsetX += num3;
			OffsetY += num4;
			SetAnchorOffset(OffsetX + 250f, OffsetY);
		}
	}

	private float GetSpeed(float delta, float target, float cur, float lastSpeed)
	{
		float num = target - cur;
		bool flag = false;
		if (num < 0f)
		{
			num = 0f - num;
			flag = true;
		}
		if (num < 1f)
		{
			return 0f;
		}
		float num2 = 0f;
		num2 = ((!(delta >= 200f)) ? (num / 200f) : (num / delta));
		if (flag)
		{
			num2 = 0f - num2;
		}
		return MathUtils.Instance.Lerp(lastSpeed, num2, 0.5f);
	}

	private void RefreshWarnAnim()
	{
		bool flag = false;
		flag = TagVisible && (double)PercentMachine.GetTargetPercent() < 0.3;
		if (flag != IsWarnAnimPlaying)
		{
			IsWarnAnimPlaying = flag;
			if (flag)
			{
				PlayTweenAnim(5);
				return;
			}
			StopTweenAnim(5);
			GetItem(1).SetAlpha(1f);
		}
	}

	private void PlayStartAnim()
	{
		PlayTweenAnim(2);
	}

	private void StopStartAnim()
	{
		StopTweenAnim(2);
	}

	private void PlayTransAnim()
	{
		PlayTweenAnim(3);
	}

	private void StopTransAnim()
	{
		StopTweenAnim(3);
	}

	private void PlayOutAnim()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		if (!IsOutAnimPlaying)
		{
			IsOutAnimPlaying = true;
			PlayTweenAnim(4);
			OutAnimTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				OutAnimTimer = null;
				IsOutAnimPlaying = false;
				RefreshVisible();
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void StopOutAnim()
	{
		DestroyOutAnimTimer();
		StopTweenAnim(4);
		IsOutAnimPlaying = false;
	}

	private void DestroyOutAnimTimer()
	{
		if (OutAnimTimer != null)
		{
			TimerSystem.Instance.Remove(OutAnimTimer);
			OutAnimTimer = null;
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (PercentMachine.Update(delta))
		{
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				sprite.SetFillAmount(PercentMachine.GetCurPercent());
			}
		}
	}
}
