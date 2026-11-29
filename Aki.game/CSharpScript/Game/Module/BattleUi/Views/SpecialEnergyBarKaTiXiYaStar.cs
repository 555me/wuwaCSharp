using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

internal class SpecialEnergyBarKaTiXiYaStar : UiPanelBase
{
	private const int ALPHA_ANIM_TIME = 300;

	public const int StarTotalNum = 6;

	private int ItemNum;

	private int CurStarNum = -1;

	private readonly List<float> TargetAlphaList = new List<float>();

	private readonly List<float> CurAlphaList = new List<float>();

	private bool IsAnyEffectPlaying;

	private float AlphaSpeed = 1f;

	protected override void OnRegisterComponent()
	{
		ItemNum = 11;
		for (int i = 0; i < ItemNum; i++)
		{
			ComponentRegisterInfos.Add((i, typeof(UUIItem)));
		}
	}

	protected override void OnStart()
	{
		for (int i = 0; i < ItemNum; i++)
		{
			TargetAlphaList.Add(1f);
			CurAlphaList.Add(1f);
		}
		AlphaSpeed = 0.0033333334f;
	}

	public void SetStarNum(int starNum)
	{
		if (CurStarNum == starNum)
		{
			return;
		}
		int num = Math.Max(starNum * 2 - 1, 0);
		if (CurStarNum == -1)
		{
			for (int i = 0; i < ItemNum; i++)
			{
				GetItem(i).SetUIActive(i < num);
				GetItem(i).SetAlpha(1f);
			}
		}
		else
		{
			int num2 = Math.Max(CurStarNum * 2 - 1, 0);
			if (num2 > num)
			{
				for (int j = num; j < num2; j++)
				{
					PlayStarHideAnim(j);
				}
			}
			else
			{
				for (int k = num2; k < num; k++)
				{
					GetItem(k).SetUIActive(true);
					StopStarHideAnim(k);
				}
			}
		}
		CurStarNum = starNum;
	}

	private void PlayStarHideAnim(int index)
	{
		TargetAlphaList[index] = 0f;
		IsAnyEffectPlaying = true;
	}

	private void StopStarHideAnim(int index)
	{
		TargetAlphaList[index] = 1f;
		CurAlphaList[index] = 1f;
		GetItem(index).SetAlpha(1f);
	}

	public void Tick(float delta)
	{
		if (!IsAnyEffectPlaying)
		{
			return;
		}
		IsAnyEffectPlaying = false;
		float num = delta * AlphaSpeed;
		for (int i = 0; i < ItemNum; i++)
		{
			if (CurAlphaList[i] == TargetAlphaList[i])
			{
				continue;
			}
			if (CurAlphaList[i] < TargetAlphaList[i])
			{
				CurAlphaList[i] = TargetAlphaList[i];
			}
			else
			{
				CurAlphaList[i] -= num;
				if (CurAlphaList[i] <= TargetAlphaList[i])
				{
					CurAlphaList[i] = TargetAlphaList[i];
				}
				else
				{
					IsAnyEffectPlaying = true;
				}
			}
			GetItem(i).SetAlpha(CurAlphaList[i]);
			if (CurAlphaList[i] == 0f)
			{
				GetItem(i).SetUIActive(false);
			}
		}
	}
}
