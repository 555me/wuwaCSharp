using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarPointItem : UiPanelBase
{
	private enum EChildType
	{
		EffectMaskItem,
		FullEffect,
		FullBgEffect,
		PointEffect1
	}

	private const int POINT_EFFECT_NUM = 3;

	private const double EFFECT_DURATION = 500.0;

	private int TotalPointNum = 1;

	private float PointWidth;

	private bool LeftToRight = true;

	private int CurNum;

	private int LeftNum;

	private int RightNum;

	private readonly List<SpecialEnergyBarPointEffectInfo> PointEffectInfoList = new List<SpecialEnergyBarPointEffectInfo>();

	private int NextPointEffectIndex;

	private bool IsAnyEffectPlaying;

	private float FullEffectBasePercent = 1f;

	private float FullBgEffectBasePercent = 1f;

	private int FullEffectPointNum;

	private int FullBgEffectPointNum;

	private UNiagaraSystem? DefaultFullEffectNiagara;

	public void InitPrefabInfo(int pointNum, float pointWidth, bool leftToRight = true)
	{
		TotalPointNum = pointNum;
		PointWidth = pointWidth;
		LeftToRight = leftToRight;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUINiagara));
		num2++;
		span[num2] = (2, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		for (int i = 0; i < 3; i++)
		{
			ComponentRegisterInfos.Add((i + 3, typeof(UUINiagara)));
		}
	}

	protected override void OnStart()
	{
		for (int i = 0; i < 3; i++)
		{
			SpecialEnergyBarPointEffectInfo specialEnergyBarPointEffectInfo = new SpecialEnergyBarPointEffectInfo();
			specialEnergyBarPointEffectInfo.Effect = GetUiNiagara(i + 3);
			((UUIItem)specialEnergyBarPointEffectInfo.Effect).SetUIActive(false);
			PointEffectInfoList.Add(specialEnergyBarPointEffectInfo);
		}
	}

	public void SetFullEffectColor(in FLinearColor color, bool isMorph = false)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		GetUiNiagara(1).SetNiagaraVarLinearColor("Color", color);
		GetUiNiagara(2).SetNiagaraVarLinearColor("Color", color);
		foreach (SpecialEnergyBarPointEffectInfo pointEffectInfo in PointEffectInfoList)
		{
			pointEffectInfo.Effect.SetNiagaraVarLinearColor("Color", color);
		}
		GetUiNiagara(1).SetNiagaraVarFloat("Default", (float)((!isMorph) ? 1 : 0));
		GetUiNiagara(1).SetNiagaraVarFloat("Shift", (float)(isMorph ? 1 : 0));
	}

	public void SetEffectBasePercent(float value)
	{
		SetEffectBasePercents(value, value);
	}

	public void SetEffectBasePercents(float fullEffectPercent, float? fullBgEffectPercent = null, int fullEffectPointNum = 0, int? fullBgEffectPointNum = null)
	{
		FullEffectBasePercent = fullEffectPercent;
		FullBgEffectBasePercent = fullBgEffectPercent ?? fullEffectPercent;
		FullEffectPointNum = fullEffectPointNum;
		FullBgEffectPointNum = fullBgEffectPointNum ?? fullEffectPointNum;
		GetUiNiagara(1).SetNiagaraVarFloat("Dissolve", FullEffectBasePercent);
		GetUiNiagara(2).SetNiagaraVarFloat("Dissolve", FullBgEffectBasePercent);
	}

	public void UpdatePercent(float percent, bool playPointEffect = true, int pointEffectOffsetNum = 0)
	{
		int num = TotalPointNum - pointEffectOffsetNum;
		int num2 = (int)Math.Ceiling(percent * (float)num);
		int num3 = ((FullEffectPointNum > 0) ? FullEffectPointNum : TotalPointNum);
		int num4 = ((FullBgEffectPointNum > 0) ? FullBgEffectPointNum : TotalPointNum);
		int num5 = (int)Math.Ceiling(percent * (float)num3);
		int num6 = (int)Math.Ceiling(percent * (float)num4);
		float num7 = FullEffectBasePercent * (float)num5 / (float)num3;
		float num8 = FullBgEffectBasePercent * (float)num6 / (float)num4;
		GetUiNiagara(1).SetNiagaraVarFloat("Dissolve", num7);
		GetUiNiagara(2).SetNiagaraVarFloat("Dissolve", num8);
		((UUIItem)GetUiNiagara(1)).SetUIActive(num7 > 0f);
		((UUIItem)GetUiNiagara(2)).SetUIActive(num8 > 0f);
		if (playPointEffect && CurNum > num2)
		{
			double finishTime = 500.0 + Time.Instance.Now;
			for (int num9 = Math.Min(num2 + 3, CurNum) - 1; num9 >= num2; num9--)
			{
				int num10 = num9 + pointEffectOffsetNum;
				if (!LeftToRight)
				{
					num10 = TotalPointNum - num10 - 1;
				}
				float anchorOffsetX = PointWidth * (float)(num10 - (TotalPointNum - 1) / 2);
				SpecialEnergyBarPointEffectInfo nextPointEffect = GetNextPointEffect();
				UUINiagara effect = nextPointEffect.Effect;
				((UUIItem)effect).SetAnchorOffsetX(anchorOffsetX);
				if (!nextPointEffect.IsPlaying)
				{
					((UUIItem)effect).SetUIActive(true);
				}
				effect.ActivateSystem(true);
				nextPointEffect.IsPlaying = true;
				nextPointEffect.FinishTime = finishTime;
			}
			IsAnyEffectPlaying = true;
		}
		CurNum = num2;
	}

	public void UpdatePercentWithVisible(float percent, bool visible, bool changeVisible, bool isStart)
	{
		if (changeVisible | isStart)
		{
			RootItem.SetUIActive(visible);
		}
		if (visible)
		{
			UpdatePercent(percent, !changeVisible && !isStart);
		}
	}

	public void UpdateLeftRightPercent(float leftPercent, float rightPercent)
	{
		int num = (int)Math.Ceiling(leftPercent * (float)TotalPointNum);
		int num2 = (int)Math.Ceiling(rightPercent * (float)TotalPointNum);
		if (LeftNum != num || RightNum != num2)
		{
			LeftNum = num;
			RightNum = num2;
			float anchorOffsetX = PointWidth * (float)num;
			GetItem(0).SetAnchorOffsetX(anchorOffsetX);
			float num3 = (float)(num2 - num) / (float)TotalPointNum;
			GetUiNiagara(1).SetNiagaraVarFloat("Dissolve", num3);
			GetUiNiagara(2).SetNiagaraVarFloat("Dissolve", num3);
		}
	}

	private SpecialEnergyBarPointEffectInfo GetNextPointEffect()
	{
		SpecialEnergyBarPointEffectInfo result = PointEffectInfoList[NextPointEffectIndex];
		NextPointEffectIndex++;
		if (NextPointEffectIndex >= 3)
		{
			NextPointEffectIndex = 0;
		}
		return result;
	}

	public void Tick(float delta)
	{
		if (!IsAnyEffectPlaying)
		{
			return;
		}
		IsAnyEffectPlaying = false;
		foreach (SpecialEnergyBarPointEffectInfo pointEffectInfo in PointEffectInfoList)
		{
			if (pointEffectInfo.IsPlaying)
			{
				if (pointEffectInfo.FinishTime <= Time.Instance.Now)
				{
					((UUIItem)pointEffectInfo.Effect).SetUIActive(false);
					pointEffectInfo.IsPlaying = false;
				}
				else
				{
					IsAnyEffectPlaying = true;
				}
			}
		}
	}

	public void ReplaceFullEffect(UNiagaraSystem niagara)
	{
		UUINiagara uiNiagara = GetUiNiagara(1);
		if (DefaultFullEffectNiagara == null)
		{
			DefaultFullEffectNiagara = uiNiagara.NiagaraSystemReference;
		}
		uiNiagara.SetNiagaraSystem(niagara);
	}

	public void ResetFullEffect()
	{
		if (DefaultFullEffectNiagara != null)
		{
			GetUiNiagara(1).SetNiagaraSystem(DefaultFullEffectNiagara);
			DefaultFullEffectNiagara = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		ResetFullEffect();
	}
}
