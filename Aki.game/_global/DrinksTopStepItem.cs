using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DrinksTopStepItem : UiPanelBase
{
	private static class EItem
	{
		public const int Self = 0;

		public const int TexEmpty = 1;

		public const int TexIcon = 2;
	}

	protected int StepType = 1;

	protected bool IsEmpty = true;

	public int Step { get; set; }

	public DrinksTopStepItem(int step)
	{
		Step = step;
		StepType = (int)DrinksUtils.GetStepType(Step);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture))
		};
	}

	public void UpdateCurState(EDrinksPlayStep curStep)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)((curStep == (EDrinksPlayStep)Step || (DrinksUtils.GetStepType((int)curStep) == EDrinksRequireType.Batching && StepType == 2)) ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		UpdateStepItem();
	}

	public void UpdateStepItem()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		DrinksResultInfo currentPlayData = DrinksModel.Instance.GetCurrentPlayData();
		if (StepType == 1)
		{
			if (currentPlayData.DrinkBase[Step] == 0)
			{
				SetEmpty(isEmpty: true);
				return;
			}
			SetEmpty(isEmpty: false);
			Nullable drinkBase = DrinksConfig.Instance.GetDrinkBase(currentPlayData.DrinkBase[Step]);
			DrinksDrinkBase value = drinkBase.Value;
			SetTextureByPath(value.DrinkIcon, GetTexture(2));
			return;
		}
		if (StepType == 3)
		{
			if (currentPlayData.Ornament == 0)
			{
				SetEmpty(isEmpty: true);
				return;
			}
			SetEmpty(isEmpty: false);
			Nullable ornament = DrinksConfig.Instance.GetOrnament(currentPlayData.Ornament);
			DrinksOrnament value2 = ornament.Value;
			SetTextureByPath(value2.Icon, GetTexture(2));
			return;
		}
		if (currentPlayData.Batching == null)
		{
			SetEmpty(isEmpty: true);
			return;
		}
		int num = Step - 2;
		if (currentPlayData.Batching.Count <= num || currentPlayData.Batching[num] == 0)
		{
			SetEmpty(isEmpty: true);
			return;
		}
		SetEmpty(isEmpty: false);
		Nullable batching = DrinksConfig.Instance.GetBatching(currentPlayData.Batching[num]);
		DrinksBatching value3 = batching.Value;
		SetTextureByPath(value3.Icon, GetTexture(2));
	}

	protected void SetEmpty(bool isEmpty)
	{
		IsEmpty = isEmpty;
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(isEmpty);
		}
		UUITexture? texture2 = GetTexture(2);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!isEmpty);
		}
	}
}
