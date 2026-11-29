using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarSlotItem : UiPanelBase
{
	private enum EChildType
	{
		BgSprite,
		BarSprite,
		EffectMaskItem,
		FullEffect,
		FullBgEffect,
		ChangeEffect,
		UseEffect,
		PointBgSprite,
		PointFgSprite
	}

	private const double EFFECT_DURATION = 500.0;

	protected int State;

	private bool IsAnyEffectPlaying;

	private double ChangeEffectFinishTime;

	private double UseEffectFinishTime;

	private float EffectBasePercent = 1f;

	private float InitStretchRight;

	private float InitWidth;

	private float InitTileX;

	private UNiagaraSystem? DefaultFullEffectNiagara;

	private float DefaultFullEffectOffsetX = -1f;

	private bool IsFullEffectOffsetModify;

	private float DefaultChangeEffectOffsetX = -1f;

	private bool IsChangeEffectOffsetModify;

	private EUseEffectMode UseEffectMode;

	private float InitUseEffectOffsetX;

	private float LastUseEffectPercent = -1f;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUINiagara));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		((UUIItem)GetSprite(0)).SetUIActive(true);
		((UUIItem)GetSprite(1)).SetUIActive(true);
		((UUIItem)GetSprite(7)).SetUIActive(true);
		((UUIItem)GetSprite(8)).SetUIActive(true);
		((UUIItem)GetUiNiagara(3)).SetUIActive(false);
		((UUIItem)GetUiNiagara(4)).SetUIActive(false);
		((UUIItem)GetUiNiagara(5)).SetUIActive(false);
		((UUIItem)GetUiNiagara(6)).SetUIActive(false);
		InitUseEffectOffsetX = ((UUIItem)GetUiNiagara(6)).GetAnchorOffsetX();
		UUISprite sprite = GetSprite(7);
		((UUIItem)GetSprite(8)).SetStretchLeft(((UUIItem)sprite).GetStretchLeft());
		InitStretchRight = ((UUIItem)sprite).GetStretchRight();
		InitWidth = ((UUIItem)sprite).Width;
		InitTileX = sprite.tileX;
	}

	public void SetBarColor(in FColor color)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(1)).SetColor(color);
	}

	public void SetPointBgColor(in FColor color)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(7)).SetColor(color);
	}

	public void SetPointColor(in FColor color)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(8)).SetColor(color);
	}

	public void SetFullEffectColor(in FLinearColor color, bool isMorph = false)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		GetUiNiagara(3).SetNiagaraVarLinearColor("Color", color);
		GetUiNiagara(4).SetNiagaraVarLinearColor("Color", color);
		GetUiNiagara(6).SetNiagaraVarLinearColor("Color", color);
		GetUiNiagara(3).SetNiagaraVarFloat("Default", (float)((!isMorph) ? 1 : 0));
		GetUiNiagara(3).SetNiagaraVarFloat("Shift", (float)(isMorph ? 1 : 0));
	}

	public void SetBgAndUseEffectColor(in FLinearColor color)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		GetUiNiagara(4).SetNiagaraVarLinearColor("Color", color);
		GetUiNiagara(6).SetNiagaraVarLinearColor("Color", color);
	}

	public void SetChangeEffectColor(in FLinearColor color)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		GetUiNiagara(5).SetNiagaraVarLinearColor("Color", color);
	}

	public void SetEffectBasePercent(float value)
	{
		EffectBasePercent = value;
		GetUiNiagara(3).SetNiagaraVarFloat("Dissolve", EffectBasePercent);
		GetUiNiagara(4).SetNiagaraVarFloat("Dissolve", EffectBasePercent);
		GetUiNiagara(5).SetNiagaraVarFloat("Dissolve", EffectBasePercent);
		GetUiNiagara(6).SetNiagaraVarFloat("Dissolve", EffectBasePercent);
	}

	public void SetFullEffectPercent(float value)
	{
		GetUiNiagara(3).SetNiagaraVarFloat("Dissolve", value);
	}

	public void SetUseEffectMode(EUseEffectMode mode)
	{
		if (UseEffectMode != mode)
		{
			UseEffectMode = mode;
		}
	}

	public virtual void UpdatePercent(float percent, bool fullEffectEnable, bool ignoreUseEffect = false)
	{
		int num = 0;
		if ((double)percent <= 1E-08)
		{
			num = -1;
		}
		else if (((double)percent >= 0.99999999) & fullEffectEnable)
		{
			num = 1;
		}
		if (State != num)
		{
			switch (num)
			{
			case -1:
				((UUIItem)GetSprite(0)).SetUIActive(true);
				((UUIItem)GetSprite(7)).SetUIActive(true);
				((UUIItem)GetSprite(8)).SetUIActive(false);
				((UUIItem)GetSprite(1)).SetUIActive(false);
				((UUIItem)GetUiNiagara(3)).SetUIActive(false);
				((UUIItem)GetUiNiagara(4)).SetUIActive(false);
				((UUIItem)GetUiNiagara(5)).SetUIActive(false);
				if (State == 1 && !ignoreUseEffect)
				{
					PlayUseEffect();
				}
				break;
			case 1:
				((UUIItem)GetSprite(0)).SetUIActive(false);
				((UUIItem)GetSprite(7)).SetUIActive(false);
				((UUIItem)GetSprite(8)).SetUIActive(false);
				((UUIItem)GetSprite(1)).SetUIActive(false);
				((UUIItem)GetUiNiagara(3)).SetUIActive(true);
				((UUIItem)GetUiNiagara(4)).SetUIActive(true);
				((UUIItem)GetUiNiagara(6)).SetUIActive(false);
				PlayChangeEffect();
				break;
			default:
				((UUIItem)GetSprite(0)).SetUIActive(true);
				((UUIItem)GetSprite(7)).SetUIActive(true);
				((UUIItem)GetSprite(8)).SetUIActive(true);
				((UUIItem)GetSprite(1)).SetUIActive(true);
				((UUIItem)GetUiNiagara(3)).SetUIActive(false);
				((UUIItem)GetUiNiagara(4)).SetUIActive(false);
				((UUIItem)GetUiNiagara(5)).SetUIActive(false);
				if (State == 1 && !ignoreUseEffect)
				{
					PlayUseEffect();
				}
				break;
			}
			State = num;
		}
		if (num == 0)
		{
			GetSprite(1).SetFillAmount(percent);
			SetPointPercent(percent);
		}
	}

	public void UpdatePercentWithVisible(float percent, bool visible, bool changeVisible, bool isStart, float lastPercent)
	{
		if (visible)
		{
			GetSprite(1).SetFillAmount(percent);
			SetPointPercent(percent);
		}
		if (isStart)
		{
			((UUIItem)GetSprite(0)).SetUIActive(visible);
			((UUIItem)GetSprite(1)).SetUIActive(visible);
			((UUIItem)GetSprite(7)).SetUIActive(visible);
			((UUIItem)GetSprite(8)).SetUIActive(visible);
			((UUIItem)GetUiNiagara(5)).SetUIActive(false);
			((UUIItem)GetUiNiagara(6)).SetUIActive(false);
		}
		else if (changeVisible)
		{
			((UUIItem)GetSprite(0)).SetUIActive(visible);
			((UUIItem)GetSprite(1)).SetUIActive(visible);
			((UUIItem)GetSprite(7)).SetUIActive(visible);
			((UUIItem)GetSprite(8)).SetUIActive(visible);
			if (visible)
			{
				((UUIItem)GetUiNiagara(5)).SetUIActive(false);
			}
			else
			{
				GetUiNiagara(5).SetNiagaraVarFloat("Dissolve", percent * EffectBasePercent);
				PlayChangeEffect();
			}
			if (visible && percent == 0f)
			{
				GetUiNiagara(6).SetNiagaraVarFloat("Dissolve", lastPercent * EffectBasePercent);
				PlayUseEffect();
			}
			else
			{
				((UUIItem)GetUiNiagara(6)).SetUIActive(false);
			}
		}
	}

	public void UpdatePercentWithFullEffect(float fullEffectPercent, float fullBgEffectPercent, bool isStart)
	{
		UpdateFullEffectDisplay(fullEffectPercent, fullBgEffectPercent, isStart);
		UpdateUseEffectByMode(fullEffectPercent, isStart);
	}

	public void UpdatePercentWithFullEffectByPoint(float percent, int pointNum, bool isStart)
	{
		if (pointNum <= 0)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)18, "整格能量条的单槽格数必须大于0", new ReadOnlySpan<(string, object)>(("格数", (object)pointNum)));
			return;
		}
		float num = MathF.Ceiling(Math.Clamp(percent, 0f, 1f) * (float)pointNum) / (float)pointNum;
		UpdateFullEffectDisplay(num, num, isStart);
		UpdateUseEffectByMode(num, isStart, -0.5f / (float)pointNum);
	}

	private void UpdateFullEffectDisplay(float fullEffectPercent, float fullBgEffectPercent, bool isStart)
	{
		if (isStart)
		{
			((UUIItem)GetSprite(1)).SetUIActive(false);
			((UUIItem)GetSprite(8)).SetUIActive(false);
			((UUIItem)GetUiNiagara(5)).SetUIActive(false);
			((UUIItem)GetUiNiagara(6)).SetUIActive(false);
			((UUIItem)GetUiNiagara(3)).SetUIActive(true);
			((UUIItem)GetUiNiagara(4)).SetUIActive(true);
		}
		GetUiNiagara(3).SetNiagaraVarFloat("Dissolve", fullEffectPercent);
		GetUiNiagara(4).SetNiagaraVarFloat("Dissolve", fullBgEffectPercent);
		((UUIItem)GetUiNiagara(3)).SetUIActive(fullEffectPercent > 0f);
		((UUIItem)GetUiNiagara(4)).SetUIActive(fullBgEffectPercent > 0f);
	}

	public void UpdatePercentWithFullEffectEnable(float percent, bool fullEffectEnable, bool ignoreUseEffect = false)
	{
		int num = 0;
		if ((double)percent <= 1E-08)
		{
			num = -1;
		}
		else if (fullEffectEnable)
		{
			num = (((double)percent < 0.99999999) ? 1 : 2);
		}
		if (State != num)
		{
			switch (num)
			{
			case -1:
				((UUIItem)GetSprite(0)).SetUIActive(true);
				((UUIItem)GetSprite(7)).SetUIActive(true);
				((UUIItem)GetSprite(8)).SetUIActive(false);
				((UUIItem)GetSprite(1)).SetUIActive(false);
				((UUIItem)GetUiNiagara(3)).SetUIActive(false);
				((UUIItem)GetUiNiagara(4)).SetUIActive(false);
				((UUIItem)GetUiNiagara(5)).SetUIActive(false);
				if (State == 1 && !ignoreUseEffect)
				{
					PlayUseEffect();
				}
				break;
			case 1:
				((UUIItem)GetSprite(0)).SetUIActive(false);
				((UUIItem)GetSprite(7)).SetUIActive(true);
				((UUIItem)GetSprite(8)).SetUIActive(false);
				((UUIItem)GetSprite(1)).SetUIActive(false);
				((UUIItem)GetUiNiagara(3)).SetUIActive(true);
				((UUIItem)GetUiNiagara(4)).SetUIActive(true);
				((UUIItem)GetUiNiagara(6)).SetUIActive(false);
				PlayChangeEffect();
				break;
			case 2:
				((UUIItem)GetSprite(0)).SetUIActive(false);
				((UUIItem)GetSprite(7)).SetUIActive(false);
				((UUIItem)GetSprite(8)).SetUIActive(false);
				((UUIItem)GetSprite(1)).SetUIActive(false);
				((UUIItem)GetUiNiagara(3)).SetUIActive(true);
				((UUIItem)GetUiNiagara(4)).SetUIActive(true);
				((UUIItem)GetUiNiagara(6)).SetUIActive(false);
				PlayChangeEffect();
				break;
			default:
				((UUIItem)GetSprite(0)).SetUIActive(true);
				((UUIItem)GetSprite(7)).SetUIActive(true);
				((UUIItem)GetSprite(8)).SetUIActive(true);
				((UUIItem)GetSprite(1)).SetUIActive(true);
				((UUIItem)GetUiNiagara(3)).SetUIActive(false);
				((UUIItem)GetUiNiagara(4)).SetUIActive(false);
				((UUIItem)GetUiNiagara(5)).SetUIActive(false);
				if (State == 1 && !ignoreUseEffect)
				{
					PlayUseEffect();
				}
				break;
			}
			State = num;
		}
		switch (num)
		{
		case 0:
			GetSprite(1).SetFillAmount(percent);
			SetPointPercent(percent);
			break;
		case 1:
		case 2:
			GetUiNiagara(3).SetNiagaraVarFloat("Dissolve", percent);
			GetUiNiagara(4).SetNiagaraVarFloat("Dissolve", percent);
			break;
		}
	}

	protected void SetPointPercent(float percent)
	{
		float num = Math.Max(0f, Math.Min(1f, percent));
		UUISprite? sprite = GetSprite(8);
		((UUIItem)sprite).SetStretchRight(InitStretchRight + InitWidth * (1f - num));
		sprite.SetTileX(InitTileX * num);
	}

	public void SetBarPercent(float percent)
	{
		((UUIItem)GetSprite(1)).SetUIActive(true);
		GetSprite(1).SetFillAmount(percent);
	}

	public void PlayUseEffectWithPercent(float percent)
	{
		GetUiNiagara(6).SetNiagaraVarFloat("Dissolve", percent * EffectBasePercent);
		PlayUseEffect();
	}

	public void UpdateUseEffectByMode(float percent, bool isStart = false, float offsetPercent = 0f)
	{
		float num = Math.Max(0f, Math.Min(1f, percent));
		if ((LastUseEffectPercent < 0f) | isStart)
		{
			LastUseEffectPercent = num;
			return;
		}
		float lastUseEffectPercent = LastUseEffectPercent;
		LastUseEffectPercent = num;
		EUseEffectMode useEffectMode = UseEffectMode;
		if (useEffectMode != EUseEffectMode.Default && useEffectMode == EUseEffectMode.EnergyDecreaseSegment)
		{
			PlayUseEffectSegment(num, lastUseEffectPercent, offsetPercent);
		}
	}

	private void PlayUseEffectSegment(float startPercent, float endPercent, float offsetPercent)
	{
		float num = Math.Max(0f, Math.Min(1f, startPercent));
		float num2 = Math.Max(0f, Math.Min(1f, endPercent)) - num;
		if (!((double)num2 <= 1E-08))
		{
			GetUiNiagara(6).SetNiagaraVarFloat("Dissolve", num2 * EffectBasePercent);
			SetUseEffectOffsetXByPercent(num + offsetPercent);
			PlayUseEffect(restart: true);
		}
	}

	protected void PlayChangeEffect()
	{
		((UUIItem)GetUiNiagara(5)).SetUIActive(true);
		IsAnyEffectPlaying = true;
		ChangeEffectFinishTime = 500.0 + Time.Instance.Now;
	}

	public void PlayChangeEffectWithPercent(float percent)
	{
		GetUiNiagara(5).SetNiagaraVarFloat("Dissolve", percent);
		PlayChangeEffect();
	}

	public void SetChangeEffectOffsetX(float offsetX)
	{
		UUINiagara uiNiagara = GetUiNiagara(5);
		if (!IsChangeEffectOffsetModify)
		{
			IsChangeEffectOffsetModify = true;
			DefaultChangeEffectOffsetX = ((UUIItem)uiNiagara).GetAnchorOffsetX();
		}
		((UUIItem)uiNiagara).SetAnchorOffsetX(offsetX);
	}

	protected void PlayUseEffect(bool restart = false)
	{
		UUINiagara uiNiagara = GetUiNiagara(6);
		if (restart)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
		((UUIItem)uiNiagara).SetUIActive(true);
		IsAnyEffectPlaying = true;
		UseEffectFinishTime = 500.0 + Time.Instance.Now;
	}

	private void SetUseEffectOffsetXByPercent(float percent)
	{
		UUINiagara? uiNiagara = GetUiNiagara(6);
		UUIItem? item = GetItem(2);
		float num = ((item != null) ? item.Width : GetRootItem().Width);
		((UUIItem)uiNiagara).SetAnchorOffsetX(InitUseEffectOffsetX + num * percent);
	}

	public void Tick(float delta)
	{
		if (!IsAnyEffectPlaying)
		{
			return;
		}
		IsAnyEffectPlaying = false;
		if (ChangeEffectFinishTime > 0.0)
		{
			if (ChangeEffectFinishTime <= Time.Instance.Now)
			{
				((UUIItem)GetUiNiagara(5)).SetUIActive(false);
				ChangeEffectFinishTime = 0.0;
			}
			else
			{
				IsAnyEffectPlaying = true;
			}
		}
		if (UseEffectFinishTime > 0.0)
		{
			if (UseEffectFinishTime <= Time.Instance.Now)
			{
				((UUIItem)GetUiNiagara(6)).SetUIActive(false);
				UseEffectFinishTime = 0.0;
			}
			else
			{
				IsAnyEffectPlaying = true;
			}
		}
	}

	public void ReplaceFullEffect(UNiagaraSystem niagara)
	{
		UUINiagara uiNiagara = GetUiNiagara(3);
		if (DefaultFullEffectNiagara == null)
		{
			DefaultFullEffectNiagara = uiNiagara.NiagaraSystemReference;
		}
		uiNiagara.SetNiagaraSystem(niagara);
	}

	public void RevertFullEffect()
	{
		if (DefaultFullEffectNiagara != null)
		{
			GetUiNiagara(3).SetNiagaraSystem(DefaultFullEffectNiagara);
			DefaultFullEffectNiagara = null;
		}
	}

	public void SetFullEffectOffsetX(float offsetX)
	{
		UUINiagara uiNiagara = GetUiNiagara(3);
		if (!IsFullEffectOffsetModify)
		{
			IsFullEffectOffsetModify = true;
			DefaultFullEffectOffsetX = ((UUIItem)uiNiagara).GetAnchorOffsetX();
		}
		((UUIItem)uiNiagara).SetAnchorOffsetX(offsetX);
	}

	public void SetFullEffectVisible(bool visible)
	{
		((UUIItem)GetUiNiagara(3)).SetUIActive(visible);
	}

	protected override void OnBeforeDestroy()
	{
		if (DefaultFullEffectNiagara != null)
		{
			GetUiNiagara(3).SetNiagaraSystem(DefaultFullEffectNiagara);
			DefaultFullEffectNiagara = null;
		}
		if (IsFullEffectOffsetModify)
		{
			((UUIItem)GetUiNiagara(3)).SetAnchorOffsetX(DefaultFullEffectOffsetX);
			IsFullEffectOffsetModify = false;
		}
		if (IsChangeEffectOffsetModify)
		{
			((UUIItem)GetUiNiagara(5)).SetAnchorOffsetX(DefaultChangeEffectOffsetX);
			IsChangeEffectOffsetModify = false;
		}
		((UUIItem)GetUiNiagara(6)).SetAnchorOffsetX(InitUseEffectOffsetX);
	}
}
