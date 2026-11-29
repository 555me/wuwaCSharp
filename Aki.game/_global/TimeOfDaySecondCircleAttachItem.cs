using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

public class TimeOfDaySecondCircleAttachItem : AutoAttachItem<TimeOfDaySecondItemSt>, IStaticVariableResetter
{
	private enum ETimeOfDaySecondItemComponents
	{
		Arrow,
		TimeText,
		CurrentTimeShowText,
		StoneBtn,
		StoneMixTexture,
		SelfItem,
		EmptyItem,
		NotEmptyItem,
		NiagaraItem
	}

	private TimeOfDaySecondItemSt? CurrentItemData;

	private readonly Rotator ArrowRotator = Rotator.Create();

	private readonly FVector DefaultScale = new FVector(0.8f, 0.8f, 0.8f);

	public static UCurveFloat? MiddleOffsetCurve;

	private const float ANIMAL_SCALE = 0.8f;

	private const int MIDDLE_TIME = 12;

	private const int FULL_ANGLE = 360;

	private const int ONE_HOUR_ANGLE = 30;

	private const float LEFT_RANGE = 0.4f;

	private const float MIDDLE_RANGE = 0.5f;

	private const float RIGHT_RANGE = 0.6f;

	private const float BORDER_ALPHA = 0.8f;

	private const float BORDER_RIGHT = 21f / 32f;

	private const float BORDER_LEFT = 11f / 32f;

	private const float BORDER_LEFT_HIDE = 1f / 32f;

	private const float BORDER_RIGHT_HIDE = 31f / 32f;

	private const float BORDER_MIDDLE = 0.5f;

	private const float STONE2_BORDER_LEFT = 0.375f;

	private const float STONE2_BORDER_RIGHT = 0.625f;

	private const float NIAGARA_MIN_VALUE = 0.2f;

	static TimeOfDaySecondCircleAttachItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public TimeOfDaySecondCircleAttachItem(AActor? uiItem = null)
		: base(uiItem)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
	}

	public static void CreateStaticDefaultValue()
	{
		MiddleOffsetCurve = null;
	}

	public static void ResetStaticDefaultValue()
	{
		MiddleOffsetCurve = null;
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickStoneBtn));
		BtnBindInfo = list2;
	}

	protected override void OnRefreshItem(TimeOfDaySecondItemSt data)
	{
		CurrentItemData = data;
		GetItem(6).SetUIActive(data == null);
		GetItem(7).SetUIActive(data != null);
		RefreshShowText();
		RefreshArrow();
		OnMoveItem();
	}

	private void RefreshShowText()
	{
		if (CurrentItemData != null)
		{
			GetText(2).SetText(CurrentItemData.ShowName, true);
			string text = TodDayTime.ConvertToHourMinuteString(CurrentItemData.SetTime);
			GetText(1).SetText(text, true);
		}
	}

	private void RefreshArrow()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentItemData != null)
		{
			int num = CurrentItemData.SetTime / 3600;
			if (num > 12)
			{
				num -= 12;
			}
			int num2 = 360 - 30 * num;
			UUIItem? item = GetItem(0);
			ArrowRotator.Yaw = num2;
			FRotator val = ArrowRotator.ToUeRotator();
			item.SetUIRelativeRotation(ref val);
		}
	}

	protected override void OnMoveItem()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		float currentMovePercentage = GetCurrentMovePercentage();
		FVector relativeScale3D = ((USceneComponent)RootItem).RelativeScale3D;
		float num = 0f;
		float alpha = 0f;
		float num2 = 0f;
		if (currentMovePercentage >= 11f / 32f && currentMovePercentage < 0.5f)
		{
			num = (currentMovePercentage - 11f / 32f) / (5f / 32f);
			alpha = MathUtils.Instance.Lerp(0.8f, 1f, num);
		}
		else if (currentMovePercentage > 1f / 32f && currentMovePercentage < 11f / 32f)
		{
			num = (currentMovePercentage - 1f / 32f) / 0.3125f;
			alpha = MathUtils.Instance.Lerp(0.4f, 0.8f, num);
		}
		else if (currentMovePercentage <= 1f / 32f)
		{
			alpha = 0.4f;
		}
		if (currentMovePercentage >= 0.5f && currentMovePercentage < 21f / 32f)
		{
			num = (currentMovePercentage - 0.5f) / (5f / 32f);
			alpha = MathUtils.Instance.Lerp(1f, 0.8f, num);
		}
		else if (currentMovePercentage >= 21f / 32f && currentMovePercentage < 31f / 32f)
		{
			num = (currentMovePercentage - 21f / 32f) / 0.3125f;
			alpha = MathUtils.Instance.Lerp(0.8f, 0.4f, num);
		}
		else if (currentMovePercentage >= 31f / 32f)
		{
			alpha = 0.4f;
		}
		GetItem(5).SetAlpha(alpha);
		if (currentMovePercentage > 0.375f && currentMovePercentage < 0.5f)
		{
			num = (currentMovePercentage - 0.375f) / 0.125f;
			alpha = MathUtils.Instance.Lerp(0f, 1f, num);
			UCurveFloat? middleOffsetCurve = MiddleOffsetCurve;
			num2 = 0f - ((middleOffsetCurve != null) ? middleOffsetCurve.GetFloatValue(1f - num) : 0f);
		}
		else if (currentMovePercentage >= 0.5f && currentMovePercentage < 0.625f)
		{
			num = (currentMovePercentage - 0.5f) / 0.125f;
			alpha = MathUtils.Instance.Lerp(1f, 0f, num);
			UCurveFloat? middleOffsetCurve2 = MiddleOffsetCurve;
			num2 = ((middleOffsetCurve2 != null) ? middleOffsetCurve2.GetFloatValue(num) : 0f);
		}
		else
		{
			alpha = 0f;
			UCurveFloat? middleOffsetCurve3 = MiddleOffsetCurve;
			float num3 = ((middleOffsetCurve3 != null) ? middleOffsetCurve3.GetFloatValue(1f) : 0f);
			num2 = ((!(currentMovePercentage < 0.375f)) ? num3 : (0f - num3));
		}
		GetItem(7).SetAnchorOffsetX(num2);
		GetItem(6).SetAnchorOffsetX(num2);
		GetItem(8).SetAlpha(Math.Max(0.2f, alpha));
		((UUIItem)GetTexture(4)).SetAlpha(alpha);
		if (currentMovePercentage >= 0.4f && currentMovePercentage <= 0.6f)
		{
			if (currentMovePercentage >= 0.4f && currentMovePercentage <= 0.5f)
			{
				num = currentMovePercentage - 0.4f;
				float num4 = MathUtils.Instance.Lerp(0.8f, 1f, num * 10f);
				FVector uIItemScale = new FVector(num4, num4, num4);
				uIItemScale.Set(num4, num4, num4);
				RootItem.SetUIItemScale(uIItemScale);
			}
			else
			{
				num = currentMovePercentage - 0.5f;
				float num5 = MathUtils.Instance.Lerp(1f, 0.8f, num * 10f);
				FVector uIItemScale2 = new FVector(num5, num5, num5);
				RootItem.SetUIItemScale(uIItemScale2);
			}
		}
		else if (relativeScale3D.X != DefaultScale.X)
		{
			RootItem.SetUIItemScale(DefaultScale);
		}
	}

	private void OnClickStoneBtn()
	{
		if (CurrentItemData != null)
		{
			EventSystem.Instance.Emit(EEventName.ClickTimeItem, this);
		}
	}

	protected override void OnUnSelect()
	{
	}

	public override void OnSelect()
	{
		TimeOfDayModel.Instance.CurrentSelectTimeItemSt = CurrentItemData;
		EventSystem.Instance.Emit(EEventName.OnSelectTimeItem);
	}
}
