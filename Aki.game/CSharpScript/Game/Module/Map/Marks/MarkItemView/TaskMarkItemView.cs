using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class TaskMarkItemView : ServerMarkItemView
{
	public readonly int QuestStepId;

	private bool IsRangeTrack;

	private bool IsCanShowRangeImage;

	private bool Flag;

	public TaskMarkItemView(ServerMarkItem holder)
		: base(holder)
	{
	}

	public override void RegisterEvents()
	{
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? holder = Holder;
		if (holder != null && holder.MapType == EMapType.WorldMap)
		{
			EventSystem.Instance.Add<int>(EEventName.WorldMapSubMapChangedFromUpdate, OnSubMapChanged);
		}
	}

	public override void UnRegisterEvents()
	{
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? holder = Holder;
		if (holder != null && holder.MapType == EMapType.WorldMap)
		{
			EventSystem.Instance.Remove<int>(EEventName.WorldMapSubMapChangedFromUpdate, OnSubMapChanged);
		}
	}

	private void OnSubMapChanged(int floorIndex)
	{
		(Holder as TaskMarkItem)?.UpdateMultiMapFloorSelectedState();
	}

	public void UpdateIcon()
	{
		MarkItemChildIconHandle.Update();
		MarkItemChildIconHandle.ApplyModified();
	}

	protected override void OnViewRefresh()
	{
		((UUIItem)GetSprite(1)).SetUIActive(true);
		MarkItemRangeHandle.SetVisible(active: false);
		Refresh();
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? holder = Holder;
		if (holder != null && holder.MapType == EMapType.WorldMap)
		{
			((TaskMarkItem)Holder).UpdateMultiMapFloorSelectedState();
		}
	}

	private void Refresh()
	{
		InitRangeImage();
		OnIconPathChanged(Holder.IconPath);
		MarkItemTopRightIconHandle.Update();
		MarkItemTopRightIconHandle.ApplyModified();
	}

	private void InitRangeImage()
	{
		IsCanShowRangeImage = false;
		float rangeSize = Holder.RangeSize;
		IsRangeTrack = rangeSize > 0f;
		if (!(rangeSize <= 0f))
		{
			UpdateRangeShow(GeneralLogicTreeUtil.Instance.GetPlayerLocation() ?? Vector.ZeroVectorProxy);
			Flag = true;
		}
	}

	protected override IMarkItemHandle CreateRangeHandle<T>(IMarkItemComponentContext markComponentContext)
	{
		return new TaskMarkItemRangeHandle(markComponentContext);
	}

	protected override void OnSafeUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? holder = Holder;
		if (holder != null && holder.MapType == EMapType.WorldMap)
		{
			Refresh();
		}
		UpdateRangeShow(playerLocation, bDragging);
	}

	public bool IsRangeImageActive()
	{
		return MarkItemRangeHandle.IsVisible;
	}

	private void UpdateRangeShow(Vector playerLocation, bool bDragging = false)
	{
		if (!IsRangeTrack)
		{
			MarkItemTrackHandle.SetVisible(Holder.IsTracked && !bDragging);
			return;
		}
		if (!Holder.IsCanShowView)
		{
			UpdateRangeImageActive(active: false);
			return;
		}
		TaskMarkItem taskMarkItem = (TaskMarkItem)Holder;
		double rangeMarkShowDis = taskMarkItem.RangeMarkShowDis;
		double num = rangeMarkShowDis + 2.0;
		bool flag = true;
		double num3;
		bool flag2;
		if (taskMarkItem.RangeMarkShowDisUp != 0.0 || taskMarkItem.RangeMarkShowDisDown != 0.0)
		{
			double num2 = (playerLocation.Z - Holder.WorldPosition.Z) * 0.009999999776482582;
			num3 = Vector.Dist2D(playerLocation, Holder.WorldPosition) * 0.009999999776482582;
			flag = num2 < taskMarkItem.RangeMarkShowDisUp && num2 > taskMarkItem.RangeMarkShowDisDown;
			flag2 = num3 > rangeMarkShowDis && num2 > taskMarkItem.RangeMarkShowDisUp && num2 < taskMarkItem.RangeMarkShowDisDown;
		}
		else
		{
			num3 = Vector.Dist(playerLocation, Holder.WorldPosition) * 0.009999999776482582;
			flag2 = num3 > rangeMarkShowDis;
		}
		MarkItemTrackHandle.SetVisible(flag2 && Holder.IsTracked);
		if (Flag)
		{
			UpdateRangeImageActive(!flag2);
			Flag = false;
		}
		else
		{
			UpdateRangeImageActive((num3 < num) & flag);
		}
	}

	private void UpdateRangeImageActive(bool active)
	{
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? holder = Holder;
		if (holder != null && holder.MapType == EMapType.WorldMap)
		{
			bool flag = ((TaskMarkItem)Holder).IsCrossInstanceDungeon();
			SetRangeImageActive(active && !flag);
		}
		else
		{
			SetRangeImageActive(active);
		}
	}

	private void SetRangeImageActive(bool active)
	{
		if (!IsRangeTrack)
		{
			return;
		}
		if (IsCanShowRangeImage == active)
		{
			CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? holder = Holder;
			if (holder != null && holder.MapType == EMapType.MiniMap)
			{
				return;
			}
		}
		IsCanShowRangeImage = active;
		MarkItemRangeHandle.SetVisible(active);
		if (MarkItemRangeHandle.IsVisibleDirty && Holder.MapType == EMapType.MiniMap)
		{
			TaskMarkItem taskMarkItem = (TaskMarkItem)Holder;
			EventSystem.Instance.Emit(EEventName.TaskRangeTrackStateChange, taskMarkItem.TrackSource, taskMarkItem.TreeIncId.Value, taskMarkItem.NodeId, taskMarkItem.MarkId, active);
		}
		bool flag = Holder.IsOutOfBound || !active;
		((UUIItem)GetSprite(1)).SetUIActive(flag);
		IsShowIcon = flag;
		if (!flag)
		{
			MarkItemChildIconHandle.SetVisible(active: false);
		}
	}
}
