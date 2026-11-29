using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

public class NoCircleAttachView<T, TAttachItem>(AActor controllerActor, bool isNeedScrollCallback = false) : AutoAttachBaseView<T, TAttachItem>(controllerActor, isNeedScrollCallback) where TAttachItem : AutoAttachItem<T>
{
	private const float FLOATDURABLENUM = 0.01f;

	private float? ReCalculateBoundary;

	private float? MoveDistance;

	private bool NeedFakeShowItem;

	private readonly List<TAttachItem> AllItemList = new List<TAttachItem>();

	public void SetIfNeedFakeItem(bool state)
	{
		NeedFakeShowItem = state;
	}

	public void SetControllerItem(UUIItem controllerItem)
	{
		ControllerItem = controllerItem;
		ControllerWidth = controllerItem.GetWidth();
		ControllerHeight = controllerItem.GetHeight();
	}

	public override TAttachItem FindAutoAttachItem()
	{
		return FindNoCircleAttachItem();
	}

	private TAttachItem FindNoCircleAttachItem()
	{
		TAttachItem val = null;
		float num = 10000000f;
		int count = Items.Count;
		for (int i = 0; i < count; i++)
		{
			float num2 = Math.Abs(Items[i].GetCurrentPosition());
			bool flag = Items[i].GetCurrentShowItemIndex() >= 0 && Items[i].GetCurrentShowItemIndex() < DataLength;
			if ((num2 < num) & flag)
			{
				val = Items[i];
				num = num2;
			}
		}
		if (val == null)
		{
			val = Items[0];
		}
		return val;
	}

	public override float GetTrueBoundary()
	{
		if (!ReCalculateBoundary.HasValue)
		{
			float num = 0f;
			for (float num2 = 0f; num2 < 1f; num2 += 0.01f)
			{
				float curveValue = GetCurveValue(BoundaryCurve, num2);
				num += 0.01f * curveValue * MoveBoundary;
			}
			ReCalculateBoundary = num;
		}
		return ReCalculateBoundary.Value;
	}

	protected override float RecalculateMoveOffset(float offset)
	{
		float num = CalculateOffset(offset);
		if (AttachDirection == EAttachDirection.Horizontal)
		{
			if (!CheckInHorizontalBounds(num))
			{
				return 0f;
			}
		}
		else if (!CheckInVerticalBounds(num))
		{
			return 0f;
		}
		return num;
	}

	private float GetNearestMiddleItemToBoundaryOffset(float offset)
	{
		TAttachItem val = FindNearestMiddleItem();
		float currentPosition = val.GetCurrentPosition();
		float num = 0f;
		if (offset > 0f)
		{
			if (GetCurrentMoveDirection() == EAttachDirection.Horizontal)
			{
				return (float)val.GetCurrentShowItemIndex() * (GetItemSize() + Gap) + currentPosition;
			}
			int num2 = DataLength - 1 - val.GetCurrentShowItemIndex();
			return -1f * ((float)num2 * (GetItemSize() + Gap)) + currentPosition;
		}
		if (GetCurrentMoveDirection() == EAttachDirection.Horizontal)
		{
			int num3 = DataLength - 1 - val.GetCurrentShowItemIndex();
			return -1f * ((float)num3 * (GetItemSize() + Gap)) + currentPosition;
		}
		return (float)val.GetCurrentShowItemIndex() * (GetItemSize() + Gap) + currentPosition;
	}

	private float CalculateOffset(float offset)
	{
		int showIndex = ((!(offset > 0f)) ? (DataLength - 1) : 0);
		if (AttachDirection != EAttachDirection.Horizontal)
		{
			showIndex = ((offset > 0f) ? (DataLength - 1) : 0);
		}
		TAttachItem showIndexItem = GetShowIndexItem(showIndex);
		if (showIndexItem == null)
		{
			float nearestMiddleItemToBoundaryOffset = GetNearestMiddleItemToBoundaryOffset(offset);
			if (Math.Abs(nearestMiddleItemToBoundaryOffset) < Math.Abs(offset))
			{
				return nearestMiddleItemToBoundaryOffset;
			}
			return offset;
		}
		float num = showIndexItem.GetCurrentPosition();
		if (-0.01f < num && num < 0.01f)
		{
			num = 0f;
		}
		float num2 = num + offset;
		if (AttachDirection != EAttachDirection.Horizontal)
		{
			num2 = num - offset;
		}
		if (offset > 0f)
		{
			if (num2 < 0f)
			{
				return offset;
			}
		}
		else if (num2 > 0f)
		{
			return offset;
		}
		return CalculateDecreaseOffset(offset, num);
	}

	private float CalculateDecreaseOffset(float offset, float currentZeroItemPosition)
	{
		float num = 0f;
		float num2 = 0f;
		if (offset > 0f)
		{
			if (currentZeroItemPosition < 0f)
			{
				num2 = 0f - currentZeroItemPosition;
			}
		}
		else if (currentZeroItemPosition > 0f)
		{
			num2 = 0f - currentZeroItemPosition;
		}
		num = 0f + num2;
		float num3 = offset - num;
		float num4 = CalculateDecreaseFactor(offset, currentZeroItemPosition);
		float num5 = num + num3 * num4;
		float num6 = currentZeroItemPosition + num5;
		if (offset > 0f)
		{
			if (num6 >= GetMoveDistance())
			{
				return (num2 > 0f) ? (num2 + GetMoveDistance()) : (GetMoveDistance() - currentZeroItemPosition);
			}
			return num5;
		}
		if (num6 <= -1f * GetMoveDistance())
		{
			return (num2 < 0f) ? (num2 + -1f * GetMoveDistance()) : (-1f * (GetMoveDistance() + currentZeroItemPosition));
		}
		return num5;
	}

	private float GetMoveDistance()
	{
		if (!MoveDistance.HasValue)
		{
			int num = 1;
			float num2 = 0f;
			for (int i = 0; (float)i < MoveBoundary; i += num)
			{
				float num3 = CalculateDecreaseFactor(num, i);
				num2 += (float)num * num3;
			}
			MoveDistance = num2;
		}
		return MoveDistance.Value;
	}

	private float CalculateDecreaseFactor(float offset, float currentZeroItemPosition)
	{
		if (GetTrueBoundary() <= 0f)
		{
			return 0f;
		}
		float num = Math.Abs(currentZeroItemPosition) / GetTrueBoundary();
		num = ((num > 1f) ? 1f : num);
		return GetCurveValue(BoundaryCurve, num);
	}

	private bool CheckInHorizontalBounds(float offset)
	{
		TAttachItem val = null;
		int count = Items.Count;
		for (int i = 0; i < count - 1; i++)
		{
			if (Items[i].GetCurrentShowItemIndex() == 0)
			{
				val = Items[i];
				break;
			}
		}
		if (val != null && offset > 0f)
		{
			float value = val.GetCurrentPosition() + offset;
			float num = 0f;
			num = Math.Abs(val.GetCurrentPosition()) + GetTrueBoundary();
			if (Math.Abs(value) > Math.Abs(num))
			{
				return false;
			}
		}
		else if (offset < 0f)
		{
			for (int j = 0; j < count; j++)
			{
				if (Items[j].GetCurrentShowItemIndex() == DataLength - 1)
				{
					float num2 = Items[j].GetCurrentPosition() + offset;
					float num3 = 0f;
					num3 = 0f - Items[j].GetCurrentPosition() - GetTrueBoundary();
					if (num2 < num3)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	private bool CheckInVerticalBounds(float offset)
	{
		TAttachItem val = null;
		int count = Items.Count;
		for (int i = 0; i < count - 1; i++)
		{
			if (Items[i].GetCurrentShowItemIndex() == 0)
			{
				val = Items[i];
				break;
			}
		}
		if (offset > 0f)
		{
			for (int j = 0; j < count; j++)
			{
				if (Items[j].GetCurrentShowItemIndex() == DataLength - 1)
				{
					float num = Items[j].GetCurrentPosition() + offset;
					float num2 = 0f;
					num2 = 0f - Items[j].GetCurrentPosition() + GetTrueBoundary();
					if (num > num2)
					{
						return false;
					}
				}
			}
		}
		else if (val != null && offset < 0f)
		{
			float value = val.GetCurrentPosition() + offset;
			float num3 = 0f;
			num3 = val.GetCurrentPosition() + GetTrueBoundary();
			if (Math.Abs(value) > Math.Abs(num3))
			{
				return false;
			}
		}
		return true;
	}

	protected override TAttachItem? FindNextDirectionItem(int direction)
	{
		int num = 0;
		int currentShowItemIndex = FindNearestMiddleItem().GetCurrentShowItemIndex();
		if (direction > 0)
		{
			num = ((currentShowItemIndex + direction >= DataLength) ? (DataLength - 1) : (currentShowItemIndex + direction));
		}
		else
		{
			num = ((currentShowItemIndex + direction > 0) ? (currentShowItemIndex + direction) : 0);
		}
		return GetShowIndexItem(num);
	}

	protected override void ReloadItems(int showItemNum, T[] data, int attachTo = 0)
	{
		int num = ((showItemNum > ShowItemNum || NeedFakeShowItem) ? (ShowItemNum + 1) : showItemNum);
		for (int i = showItemNum; i < AllItemList.Count; i++)
		{
			AllItemList[i].SetUiActive(visibility: false);
		}
		Items = new List<TAttachItem>();
		for (int j = 0; j < num; j++)
		{
			if (j >= AllItemList.Count)
			{
				LguiUtil instance = LguiUtil.Instance;
				AActor? sourceActor = SourceActor;
				AActor arg = instance.DuplicateActor((sourceActor is AUIBaseActor) ? sourceActor : null, (USceneComponent?)(object)ControllerItem);
				TAttachItem val = CreateItemFunction(arg, j, ShowItemNum);
				val.SetSourceView(this);
				Items.Add(val);
				AllItemList.Add(val);
			}
			else
			{
				Items.Add(AllItemList[j]);
			}
			Items[j].SetIfNeedShowFakeItem(NeedFakeShowItem);
			Items[j].SetItemIndex(j);
			Items[j].SetUiActive(visibility: true);
			Items[j].SetData(data);
			Items[j].InitItem();
		}
		RefreshItems();
		ForceUnSelectItems();
		AttachToIndex(attachTo, force: true);
	}

	public override bool GetIfCircle()
	{
		return false;
	}

	public void SetShowItemNum(int showItemNum)
	{
		ShowItemNum = showItemNum;
	}
}
