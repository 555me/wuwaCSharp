using System;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

namespace CSharpScript.Game.Module.ComboTimeline.View;

internal sealed class ComboTimelineReplayScrollView : NoCircleAttachView<ComboTimelineReplayNodeData, ComboTimelineReplayNode>
{
	private readonly Action OnMoved;

	private float TargetOffset;

	public bool IsManualScrollEnabled { get; private set; }

	public ComboTimelineReplayScrollView(AActor controllerActor, Action onMoved)
		: base(controllerActor, false)
	{
		OnMoved = onMoved;
		SetMoveItemsCallback(onMoved);
	}

	public void SetManualScroll(bool enabled)
	{
		IsManualScrollEnabled = enabled;
		StopMovement();
		if (enabled)
		{
			EnableDragEvent();
		}
		else
		{
			DisableDragEvent();
		}
	}

	public float GetCurrentOffset()
	{
		if (Items.Count != 0)
		{
			return Items[0].GetCurrentPosition() - (float)Items[0].GetCurrentShowItemIndex() * GetItemGapSize();
		}
		return 0f;
	}

	public void ScrollToOffset(float offset, bool force)
	{
		if (!force && !IsManualScrollEnabled && offset == TargetOffset)
		{
			return;
		}
		TargetOffset = offset;
		float offset2 = offset - GetCurrentOffset();
		VelocityMoveState = false;
		if (force || CommonConfig.Instance.GetAutoAttachInertiaTime().GetValueOrDefault() <= 0f)
		{
			InertiaState = false;
			foreach (ComboTimelineReplayNode item in Items)
			{
				item.MoveItem(offset2);
			}
			OnMoved();
		}
		else
		{
			SetMoveTypeOffset(EMoveType.Inertia, offset2);
			CurrentRunningElasticTime = 0f;
			InertiaState = true;
		}
	}

	public override void ScrollToItem(ComboTimelineReplayNode item, bool force = false)
	{
		if (!IsManualScrollEnabled)
		{
			base.ScrollToItem(item, force);
		}
		else
		{
			ScrollToOffset(ClampManualOffset(GetCurrentOffset() - item.GetCurrentPosition()), force);
		}
	}

	private float ClampManualOffset(float offset)
	{
		float firstNodePosition = ComboTimelineReplayNodeLayout.GetFirstNodePosition(ControllerWidth);
		float min = firstNodePosition - ComboTimelineReplayNodeLayout.GetScrollDistance(DataLength - 1, DataLength, ControllerWidth);
		return Math.Clamp(offset, min, firstNodePosition);
	}

	public override float GetTrueBoundary()
	{
		return 0f;
	}

	protected override float RecalculateMoveOffset(float offset)
	{
		if (!IsManualScrollEnabled)
		{
			return offset;
		}
		float currentOffset = GetCurrentOffset();
		return ClampManualOffset(currentOffset + offset) - currentOffset;
	}
}
