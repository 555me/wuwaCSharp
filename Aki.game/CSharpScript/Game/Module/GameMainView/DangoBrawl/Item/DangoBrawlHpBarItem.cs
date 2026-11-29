using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;
using CSharpScript.Game.Module.GameMainView.DangoBrawl.Item.ShieldFSM;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;

public class DangoBrawlHpBarItem : UiPanelBase
{
	private enum EComp
	{
		SpriteHp,
		SpriteHpWhite,
		SpriteHpLight,
		TxtShield,
		TxtHpNum,
		SpriteHpIncrease,
		PanelShield
	}

	private const int TICK_INTERVAL = 50;

	private int AnimDelay = 500;

	private const int DEFAULT_HP_CHANGE_COLOR = 25;

	private readonly bool IsSelf;

	private float TweenSpeed;

	private float HpChangeColorRatio = 0.25f;

	private TimerHandle? TickHandle;

	private DangoBrawlShieldAnimator? ShieldAnimator;

	private bool NeedTick;

	private double StartAnimTime;

	private float CurAnimHp;

	private int CurTargetHp;

	private int TargetMaxHp;

	public DangoBrawlHpBarItem(bool isSelf)
	{
		IsSelf = isSelf;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		AnimDelay = DangoBrawlConfig.Instance.GetHpTweenDelay();
		int hpTweenTime = DangoBrawlConfig.Instance.GetHpTweenTime();
		TweenSpeed = ((hpTweenTime > 0) ? (1f / (float)hpTweenTime) : 0f);
		int hpChangeColor = DangoBrawlConfig.Instance.GetHpChangeColor(ActivityDangoBrawlController.Instance.MyActivityId);
		HpChangeColorRatio = (float)hpChangeColor / 100f;
		UUIItem item = GetItem(6);
		if (item != null)
		{
			ShieldAnimator = new DangoBrawlShieldAnimator(RootItem, item, GetText(3), DangoBrawlConfig.Instance.GetShieldAnimDelay());
		}
		TickHandle = TimerSystem.Instance.Forever((TTimerAction)OnTick, 50f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnBeforeDestroy()
	{
		if (TickHandle != null)
		{
			TimerSystem.Instance.Remove(TickHandle);
			TickHandle = null;
		}
		ShieldAnimator?.Clear();
		ShieldAnimator = null;
	}

	public void RefreshBind()
	{
		ActivityGameplayEntity entity = DangoBrawlModel.Instance.GetBattleManager().GetEntity(IsSelf);
		if (entity == null)
		{
			return;
		}
		DangoAttributeComponent dangoAttributeComponent = entity.CheckGetComponent<DangoAttributeComponent>();
		if (dangoAttributeComponent != null)
		{
			dangoAttributeComponent.AddChangedListener(0, OnMaxHpChanged);
			dangoAttributeComponent.AddChangedListener(1, OnHpChanged);
			dangoAttributeComponent.AddChangedListener(7, OnShieldChanged);
			UUISprite? sprite = GetSprite(2);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			InitAttribute();
		}
	}

	public void OnBeginFatigue()
	{
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	protected void InitAttribute()
	{
		int attr = GetAttr((DangoBrawlProType)0);
		int attr2 = GetAttr((DangoBrawlProType)1);
		int attr3 = GetAttr((DangoBrawlProType)7);
		RefreshHpBar(attr2, attr2, attr, attr);
		ShieldAnimator?.Init(attr3);
	}

	private void OnMaxHpChanged(int oldValue, int newValue)
	{
		int attr = GetAttr((DangoBrawlProType)1);
		RefreshHpBar(attr, attr, oldValue, newValue);
	}

	private void OnHpChanged(int oldValue, int newValue)
	{
		int attr = GetAttr((DangoBrawlProType)0);
		RefreshHpBar(oldValue, newValue, attr, attr);
	}

	private void OnShieldChanged(int oldValue, int newValue)
	{
		ShieldAnimator?.SetShield(newValue);
	}

	private int GetAttr(DangoBrawlProType type)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected I4, but got Unknown
		return (DangoBrawlModel.Instance.GetBattleManager().GetEntity(IsSelf)?.CheckGetComponent<DangoAttributeComponent>())?.GetAttribute((int)type) ?? 0;
	}

	private void RefreshHpBar(int oldHp, int newHp, int oldMaxHp, int newMaxHp)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		float num = ((newMaxHp > 0) ? ((float)newHp / (float)newMaxHp) : 0f);
		UUISprite sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(num);
		}
		if (sprite != null)
		{
			bool flag = num <= HpChangeColorRatio;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag, ref val);
		}
		CurTargetHp = newHp;
		TargetMaxHp = newMaxHp;
		UUISprite sprite2 = GetSprite(1);
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText($"{newHp}/{newMaxHp}", true);
		}
		bool needTick = NeedTick;
		NeedTick = oldHp > newHp;
		if (!NeedTick)
		{
			if (sprite2 != null)
			{
				sprite2.SetFillAmount(num);
			}
		}
		else if (!needTick)
		{
			StartAnimTime = Time.Instance.Now;
			CurAnimHp = oldHp;
			float fillAmount = ((newMaxHp > 0) ? (CurAnimHp / (float)newMaxHp) : 0f);
			if (sprite2 != null)
			{
				sprite2.SetFillAmount(fillAmount);
			}
		}
	}

	private void OnTick(float delta)
	{
		ShieldAnimator?.Tick();
		if (NeedTick && !(Time.Instance.Now - StartAnimTime < (double)AnimDelay))
		{
			CurAnimHp -= delta * TweenSpeed * (float)TargetMaxHp;
			if (CurAnimHp <= (float)CurTargetHp)
			{
				CurAnimHp = CurTargetHp;
				NeedTick = false;
			}
			float fillAmount = ((TargetMaxHp > 0) ? (CurAnimHp / (float)TargetMaxHp) : 0f);
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				sprite.SetFillAmount(fillAmount);
			}
		}
	}
}
