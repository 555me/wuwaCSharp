using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoAttach;

public class CircleAttachView<T, TAttachItem> : AutoAttachBaseView<T, TAttachItem> where TAttachItem : AutoAttachItem<T>
{
	public CircleAttachView(AActor controllerActor, bool isNeedScrollCallback = false)
		: base(controllerActor, isNeedScrollCallback)
	{
	}

	public override TAttachItem FindAutoAttachItem()
	{
		return FindNearestMiddleItem();
	}

	protected override float RecalculateMoveOffset(float offset)
	{
		return offset;
	}

	protected override void ReloadItems(int showItemNum, T[] data, int attachTo = 0)
	{
		if (showItemNum < ShowItemNum)
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)28, "组件数据长度需要大于等于展示长度", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int count = Items.Count;
		for (int i = 0; i < count; i++)
		{
			Items[i].SetUiActive(visibility: false);
		}
		for (int j = 0; j < ShowItemNum + 1; j++)
		{
			if (j >= Items.Count)
			{
				LguiUtil instance = LguiUtil.Instance;
				AActor? sourceActor = SourceActor;
				AActor arg = instance.DuplicateActor((sourceActor is AUIBaseActor) ? sourceActor : null, (USceneComponent?)(object)ControllerItem);
				TAttachItem val = CreateItemFunction(arg, j, ShowItemNum);
				val.SetSourceView(this);
				Items.Add(val);
			}
			Items[j].SetItemIndex(j);
			Items[j].SetUiActive(visibility: true);
			Items[j].SetData(data);
			Items[j].InitItem();
		}
		RefreshItems();
		ForceUnSelectItems();
		AttachToIndex(attachTo, force: true);
	}

	protected override TAttachItem? FindNextDirectionItem(int direction)
	{
		TAttachItem val = FindNearestMiddleItem();
		List<TAttachItem> items = GetItems();
		if (items == null || val == null)
		{
			return null;
		}
		TAttachItem result = val;
		float currentPosition = val.GetCurrentPosition();
		int count = items.Count;
		float num = 99999f;
		if (direction > 0)
		{
			for (int i = 0; i < count; i++)
			{
				float currentPosition2 = items[i].GetCurrentPosition();
				if (currentPosition2 > currentPosition && currentPosition2 - currentPosition < num)
				{
					result = items[i];
					num = currentPosition2 - currentPosition;
				}
			}
		}
		else
		{
			for (int j = 0; j < count; j++)
			{
				float currentPosition3 = items[j].GetCurrentPosition();
				if (currentPosition3 < currentPosition && currentPosition - currentPosition3 < num)
				{
					result = items[j];
					num = currentPosition - currentPosition3;
				}
			}
		}
		return result;
	}

	public override bool GetIfCircle()
	{
		return true;
	}

	public void MoveToNextItem(int direction)
	{
		if (!MovingState())
		{
			ForceUnSelectItems();
			int num = GetCurrentSelectIndex() + direction;
			if (num < 0)
			{
				num = DataLength - 1;
			}
			else if (num >= DataLength)
			{
				num = 0;
			}
			CurrentSelectItemIndex = num;
			float num2 = (float)GetAutoAttachMoveMinusOffsetDirection() * GetItemGapSize();
			SetMoveTypeOffset(EMoveType.Inertia, (0f - num2) * (float)direction);
			CurrentRunningElasticTime = 0f;
			InertiaState = true;
			Tick(0f);
		}
	}
}
