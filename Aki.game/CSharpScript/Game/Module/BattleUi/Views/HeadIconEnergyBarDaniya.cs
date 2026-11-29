using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HeadIconEnergyBarDaniya : HeadIconEnergyBarBase
{
	private enum EState
	{
		StateA,
		StateB
	}

	private enum EChildType
	{
		PnBarA,
		PnlNorA,
		BarNorA,
		PnlBurstA,
		BarNorLightA,
		PnBarB,
		PnlNorB,
		BarNorB,
		PnlBurstB,
		BarNorLightB
	}

	private const float SHOW_LIGHT_VALUE = 0.5f;

	private EState CurState;

	private readonly bool ImmediateMode = true;

	private bool LightVisible;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.形态标识.白形态"], OnStyleChanged);
		bool tagExist = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1DaniyaMd10011.形态标识.白形态"]) ?? false;
		OnStyleChanged(0, tagExist);
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		RefreshBarPercent(bForce: true);
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	private void OnStyleChanged(int tagId, bool tagExist)
	{
		CurState = ((!tagExist) ? EState.StateB : EState.StateA);
		GetItem(0).SetUIActive(tagExist);
		GetItem(5).SetUIActive(!tagExist);
		RefreshBarPercent(bForce: true);
	}

	private void RefreshBarPercent(bool bForce = false)
	{
		float num = (ImmediateMode ? PercentMachine.GetTargetPercent() : PercentMachine.GetCurPercent());
		EChildType name = ((CurState == EState.StateA) ? EChildType.BarNorA : EChildType.BarNorB);
		GetSprite((int)name).SetFillAmount(num);
		bool flag = num > 0.5f;
		if ((LightVisible != flag) | bForce)
		{
			LightVisible = flag;
			EChildType name2 = ((CurState == EState.StateA) ? EChildType.PnlBurstA : EChildType.PnlBurstB);
			GetItem((int)name2).SetUIActive(flag);
		}
		if (flag)
		{
			EChildType name3 = ((CurState == EState.StateA) ? EChildType.BarNorLightA : EChildType.BarNorLightB);
			GetSprite((int)name3).SetFillAmount(num);
		}
	}
}
