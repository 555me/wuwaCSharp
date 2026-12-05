using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class StrengthUpgradeBarItem : UiPanelBase
{
	private IStrengthUpgradeData? Data;

	private List<UUIItem>? LineItemList;

	private FRotator RotationCache = new FRotator(0f, 0f, 0f);

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		LineItemList = new List<UUIItem>();
		LineItemList.Add(GetItem(1));
	}

	public void Update(IStrengthUpgradeData data)
	{
		Data = data;
		Refresh();
	}

	public void Refresh()
	{
		if (Data != null)
		{
			int singleStrengthValue = Data.SingleStrengthValue;
			int maxSingleStrengthItemCount = Data.MaxSingleStrengthItemCount;
			int num = Math.Min(Data.MaxStrength / singleStrengthValue, maxSingleStrengthItemCount);
			RefreshLineItem(num);
			GetSprite(0).SetFillAmount(1f / (float)num);
		}
	}

	private void RefreshLineItem(int count)
	{
		if (LineItemList != null)
		{
			UUIItem item = GetItem(1);
			UUIItem parentAsUIItem = item.GetParentAsUIItem();
			for (int i = LineItemList.Count; i < count; i++)
			{
				LineItemList.Add(LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)parentAsUIItem));
			}
			float num = 360f / (float)count;
			float num2 = 0f;
			for (int j = 0; j < count; j++)
			{
				UUIItem val = LineItemList[j];
				RotationCache.Yaw = num2;
				val.SetUIRelativeRotation(ref RotationCache);
				num2 += num;
			}
		}
	}

	public StrengthUpgradeBarItem()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
	}
}
