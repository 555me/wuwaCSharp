using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class TimeOfDaySecondCircleItem(AActor uiItem) : AutoAttachExhibitionItemAbstract(uiItem)
{
	private enum ETimeOfDaySecondItemComponents
	{
		Arrow,
		TimeText,
		CurrentTimeShowText,
		StoneBtn,
		StoneMixTexture,
		SelfItem
	}

	private TimeOfDaySecondItemSt[]? Data;

	private TimeOfDaySecondItemSt? CurrentItemData;

	private readonly Rotator ArrowRotator = Rotator.Create();

	private readonly FVector DefaultScale = new FVector(0.9f, 0.9f, 0.9f);

	private const float ANIMAL_SCALE = 0.9f;

	private const int MIDDLE_TIME = 12;

	private const int FULL_ANGLE = 360;

	private const int ONE_HOUR_ANGLE = 30;

	private const float LEFT_RANGE = 0.4f;

	private const float MIDDLE_RANGE = 0.5f;

	private const float RIGHT_RANGE = 0.6f;

	private const float BORDER_ALPHA = 0.65f;

	private const float BORDER_RIGHT = 0.9f;

	private const float BORDER_LEFT = 0.1f;

	private const float BORDER_LEFT_HIDE = 0.04f;

	private const float BORDER_RIGHT_HIDE = 0.96f;

	private const float BORDER_MIDDLE = 0.5f;

	private const float STONE2_BORDER_LEFT = 0.3f;

	private const float STONE2_BORDER_RIGHT = 0.7f;

	private readonly Action OnClickStoneBtn = () =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		ComponentRegisterInfos = list;
		Action item = () =>
		{
			OnClickStoneBtn();
		};
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, item);
		BtnBindInfo = list2;
	}

	public override void RefreshItem(int showItemIndex)
	{
		CurrentShowItemIndex = showItemIndex;
		CurrentItemData = Data[showItemIndex];
		RefreshShowText();
		RefreshArrow();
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

	public override void SetData(object param)
	{
		Data = (TimeOfDaySecondItemSt[])param;
	}

	public override void OnMoveItem(float offset)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		float width = GetAttachItem().ExhibitionView.ItemActor.GetWidth();
		UUIItem rootItem = GetRootItem();
		float num = (rootItem.GetAnchorOffsetX() + width / 2f) / width;
		FVector relativeScale3D = ((USceneComponent)rootItem).RelativeScale3D;
		float num2 = 0f;
		float alpha = 0f;
		if (num > 0.1f && num < 0.5f)
		{
			num2 = (num - 0.1f) / 0.4f;
			alpha = MathUtils.Instance.Lerp(0.65f, 1f, num2);
		}
		else if (num > 0.04f && num < 0.1f)
		{
			num2 = (num - 0.04f) / 0.060000002f;
			alpha = MathUtils.Instance.Lerp(0f, 0.65f, num2);
		}
		else if (num <= 0.04f)
		{
			alpha = 0f;
		}
		if (num >= 0.5f && num < 0.9f)
		{
			num2 = (num - 0.5f) / 0.39999998f;
			alpha = MathUtils.Instance.Lerp(1f, 0.65f, num2);
		}
		else if (num >= 0.9f && num < 0.96f)
		{
			num2 = (num - 0.9f) / 0.060000002f;
			alpha = MathUtils.Instance.Lerp(0.65f, 0f, num2);
		}
		else if (num >= 0.96f)
		{
			alpha = 0f;
		}
		GetItem(5).SetAlpha(alpha);
		if (num > 0.3f && num < 0.5f)
		{
			num2 = (num - 0.3f) / 0.19999999f;
			alpha = MathUtils.Instance.Lerp(0f, 1f, num2);
		}
		else if (num >= 0.5f && num < 0.7f)
		{
			num2 = (num - 0.5f) / 0.19999999f;
			alpha = MathUtils.Instance.Lerp(1f, 0f, num2);
		}
		else
		{
			alpha = 0f;
		}
		((UUIItem)GetTexture(4)).SetAlpha(alpha);
		if (num >= 0.4f && num <= 0.6f)
		{
			if (num >= 0.4f && num <= 0.5f)
			{
				num2 = num - 0.4f;
				float num3 = MathUtils.Instance.Lerp(0.9f, 1f, num2 * 10f);
				FVector uIItemScale = new FVector(num3, num3, num3);
				rootItem.SetUIItemScale(uIItemScale);
			}
			else
			{
				num2 = num - 0.5f;
				float num4 = MathUtils.Instance.Lerp(1f, 0.9f, num2 * 10f);
				FVector uIItemScale2 = new FVector(num4, num4, num4);
				rootItem.SetUIItemScale(uIItemScale2);
			}
		}
		else if (relativeScale3D.X != DefaultScale.X)
		{
			rootItem.SetUIItemScale(DefaultScale);
		}
	}

	public override void OnUnSelect()
	{
	}

	public override void OnSelect()
	{
		TimeOfDayModel.Instance.CurrentSelectTimeItemSt = CurrentItemData;
		EventSystem.Instance.Emit(EEventName.OnSelectTimeItem);
	}
}
