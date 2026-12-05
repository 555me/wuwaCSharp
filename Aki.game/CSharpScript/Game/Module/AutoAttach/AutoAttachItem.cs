using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoAttach;

public abstract class AutoAttachItem<T> : UiPanelBase
{
	protected int CurrentShowItemIndex;

	private int CreateIndex;

	private int DataLength;

	protected bool SelectState;

	private readonly bool IfShowOverSizeItem;

	private bool IfNeedShowFakeItem;

	protected IAutoAttachBaseView<T>? SourceView;

	protected EAttachDirection? CurrentMoveDirection;

	protected T[]? AllData;

	protected bool DragState;

	private UUIExtendToggle? SelectToggle;

	private bool SelectToggleInited;

	public AutoAttachItem(AActor? uiItem = null)
	{
		if (uiItem != null)
		{
			CreateThenShowByActor(uiItem);
		}
	}

	public void SetData(T[] dataArray)
	{
		AllData = dataArray;
	}

	public void SetIfNeedShowFakeItem(bool state)
	{
		IfNeedShowFakeItem = state;
	}

	public void SetSourceView(IAutoAttachBaseView<T> view)
	{
		SourceView = view;
		CurrentMoveDirection = SourceView.GetCurrentMoveDirection();
	}

	public void SetItemIndex(int index)
	{
		CreateIndex = index;
	}

	public int GetItemIndex()
	{
		return CreateIndex;
	}

	public void InitItem()
	{
		TryInitSelectToggle();
		DataLength = SourceView.GetDataLength();
		if (CreateIndex < DataLength)
		{
			CurrentShowItemIndex = CreateIndex;
		}
		else
		{
			CurrentShowItemIndex = CreateIndex - SourceView.GetShowItemNum();
		}
		InitPosition();
	}

	private void InitPosition()
	{
		ResetPosition();
		if (SourceView != null)
		{
			int num = (int)Math.Floor((double)SourceView.GetShowItemNum() / 2.0);
			float itemSize = SourceView.GetItemSize();
			float gap = SourceView.GetGap();
			float num2 = 0f;
			if (SourceView.GetIfCircle())
			{
				num2 = (float)(CreateIndex - num) * (itemSize + gap);
			}
			else
			{
				num2 = ((CurrentMoveDirection != EAttachDirection.Horizontal) ? ((float)(num - CreateIndex) * (itemSize + gap)) : ((float)(CreateIndex - num) * (itemSize + gap)));
			}
			MoveItem(num2);
		}
	}

	private void ResetPosition()
	{
		RootItem.SetAnchorOffsetX(0f);
		RootItem.SetAnchorOffsetY(0f);
	}

	public void MoveItem(float offset)
	{
		int currentShowItemIndex = CurrentShowItemIndex;
		(float, int) moveOffsetFinalPositionAndShowIndex = GetMoveOffsetFinalPositionAndShowIndex(offset);
		CurrentShowItemIndex = moveOffsetFinalPositionAndShowIndex.Item2;
		if (CurrentMoveDirection == EAttachDirection.Horizontal)
		{
			RootItem.SetAnchorOffsetX(moveOffsetFinalPositionAndShowIndex.Item1);
		}
		else
		{
			RootItem.SetAnchorOffsetY(moveOffsetFinalPositionAndShowIndex.Item1);
		}
		if (!SourceView.GetIfCircle() && !IfShowOverSizeItem)
		{
			bool uIActive = (CurrentShowItemIndex >= 0 && CurrentShowItemIndex < DataLength) || IfNeedShowFakeItem;
			RootItem.SetUIActive(uIActive);
		}
		if (currentShowItemIndex != CurrentShowItemIndex)
		{
			RefreshItem();
		}
		RefreshSelectToggleState();
		OnMoveItem();
	}

	public float GetCurrentMovePercentage()
	{
		float viewSize = SourceView.GetViewSize();
		return (GetCurrentPosition() + viewSize / 2f) / viewSize;
	}

	private (float, int) GetMoveOffsetFinalPositionAndShowIndex(float offset)
	{
		float checkPosition = GetCurrentPosition() + offset;
		if (SourceView.GetIfCircle())
		{
			return GetCircleMoveOffsetPositionAndShowIndex(checkPosition);
		}
		return GetNoCircleMoveOffsetPositionAndShowIndex(checkPosition);
	}

	private (float, int) GetCircleMoveOffsetPositionAndShowIndex(float checkPosition)
	{
		float num = checkPosition;
		int num2 = CurrentShowItemIndex;
		float itemSize = SourceView.GetItemSize();
		float gap = SourceView.GetGap();
		int showItemNum = SourceView.GetShowItemNum();
		if (!CheckIfInSizeOneBorder(num))
		{
			while (!CheckIfInSizeOneBorder(num))
			{
				num -= (itemSize + gap) * (float)Math.Ceiling((double)showItemNum + 1.0);
				num2 -= showItemNum + 1;
			}
			while (num2 < 0)
			{
				num2 = DataLength + num2;
			}
		}
		else if (!CheckIfInSizeTwoBorder(num))
		{
			while (!CheckIfInSizeTwoBorder(num))
			{
				num += (itemSize + gap) * (float)Math.Ceiling((double)showItemNum + 1.0);
				num2 += showItemNum + 1;
			}
			while (num2 >= DataLength)
			{
				num2 -= DataLength;
			}
		}
		return (num, num2);
	}

	private (float, int) GetNoCircleMoveOffsetPositionAndShowIndex(float checkPosition)
	{
		float num = checkPosition;
		int num2 = CurrentShowItemIndex;
		float itemSize = SourceView.GetItemSize();
		float gap = SourceView.GetGap();
		int showItemNum = SourceView.GetShowItemNum();
		if (!CheckIfInSizeOneBorder(num))
		{
			while (!CheckIfInSizeOneBorder(num))
			{
				num -= (itemSize + gap) * (float)Math.Ceiling((double)showItemNum + 1.0);
				num2 = ((CurrentMoveDirection != EAttachDirection.Horizontal) ? (num2 + (showItemNum + 1)) : (num2 - (showItemNum + 1)));
			}
		}
		else if (!CheckIfInSizeTwoBorder(num))
		{
			while (!CheckIfInSizeTwoBorder(num))
			{
				num += (itemSize + gap) * (float)Math.Ceiling((double)showItemNum + 1.0);
				num2 = ((CurrentMoveDirection != EAttachDirection.Horizontal) ? (num2 - (showItemNum + 1)) : (num2 + (showItemNum + 1)));
			}
		}
		return (num, num2);
	}

	public int GetCurrentShowItemIndex()
	{
		return CurrentShowItemIndex;
	}

	protected bool GetCurrentSelectedState()
	{
		return SourceView.GetCurrentSelectIndex() == GetCurrentShowItemIndex();
	}

	public bool GetSelectedState()
	{
		return SelectState;
	}

	public void Select()
	{
		if (!SelectState)
		{
			SelectState = true;
			RefreshSelectToggleState();
			OnSelect();
		}
	}

	public void OnControllerDragStart()
	{
		DragState = true;
	}

	public void OnControllerDragEnd()
	{
		DragState = false;
	}

	public void ForceUnSelectItem()
	{
		SelectState = false;
		RefreshSelectToggleState();
		OnUnSelect();
	}

	protected virtual UUIExtendToggle? GetSelectToggle()
	{
		return null;
	}

	protected virtual void OnSelectToggleClick()
	{
	}

	private void TryInitSelectToggle()
	{
		if (!SelectToggleInited)
		{
			SelectToggleInited = true;
			SelectToggle = GetSelectToggle();
			UUIExtendToggle? selectToggle = SelectToggle;
			if (selectToggle != null)
			{
				selectToggle.OnStateChange.Add((Action<EToggleState>)OnSelectToggleStateChange);
			}
		}
	}

	private void OnSelectToggleStateChange(EToggleState state)
	{
		RefreshSelectToggleState();
		OnSelectToggleClick();
	}

	private void RefreshSelectToggleState()
	{
		UUIExtendToggle? selectToggle = SelectToggle;
		if (selectToggle != null)
		{
			selectToggle.SetToggleStateForce((EToggleState)(SelectState ? 1 : 0), false, false, false);
		}
	}

	protected override void OnBeforeDestroyImplement()
	{
		base.OnBeforeDestroyImplement();
		UUIExtendToggle? selectToggle = SelectToggle;
		if (selectToggle != null)
		{
			selectToggle.OnStateChange.Remove((Action<EToggleState>)OnSelectToggleStateChange);
		}
		SelectToggle = null;
	}

	public float GetCurrentPosition()
	{
		if (CurrentMoveDirection == EAttachDirection.Horizontal)
		{
			return RootItem.GetAnchorOffsetX();
		}
		return RootItem.GetAnchorOffsetY();
	}

	public void RefreshItem()
	{
		T data = default;
		bool flag = false;
		if (AllData != null && CurrentShowItemIndex >= 0 && CurrentShowItemIndex < AllData.Length)
		{
			data = AllData[CurrentShowItemIndex];
			flag = true;
		}
		if (!IfShowOverSizeItem && !flag)
		{
			if (IfNeedShowFakeItem)
			{
				OnRefreshItem(default);
			}
		}
		else
		{
			OnRefreshItem(data);
		}
	}

	protected abstract void OnRefreshItem(T data);

	public abstract void OnSelect();

	protected abstract void OnUnSelect();

	protected abstract void OnMoveItem();

	private bool CheckIfInSizeOneBorder(float prePosition)
	{
		float itemSize = SourceView.GetItemSize();
		float gap = SourceView.GetGap();
		int showItemNum = SourceView.GetShowItemNum();
		float num = (itemSize + gap) * (float)Math.Ceiling((double)(showItemNum + 1) / 2.0) + SourceView.GetTrueBoundary();
		if (prePosition > num)
		{
			return false;
		}
		return true;
	}

	private bool CheckIfInSizeTwoBorder(float prePosition)
	{
		float itemSize = SourceView.GetItemSize();
		float gap = SourceView.GetGap();
		int showItemNum = SourceView.GetShowItemNum();
		float num = (0f - (itemSize + gap)) * (float)Math.Ceiling((double)showItemNum / 2.0) - SourceView.GetTrueBoundary();
		if (prePosition < num)
		{
			return false;
		}
		return true;
	}
}
