using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class TemporaryTeleportMarkItemView : ServerMarkItemView
{
	public TemporaryTeleportMarkItemView(TemporaryTeleportMarkItem holder)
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

	protected override void OnViewRefresh()
	{
		OnIconPathChanged(Holder.IconPath);
		UpdateDisableState();
	}

	protected override void OnSelectedStateChange(bool newState)
	{
		if (((TemporaryTeleportMarkItem)Holder).IsServerDisable)
		{
			ScrollingTipsController.Instance.ShowTipsById("Map_TeleportMark_Disable_Tips");
		}
	}

	protected override void OnSafeUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		if (Holder != null)
		{
			UpdateDisableState();
		}
	}

	private void UpdateDisableState()
	{
		TemporaryTeleportMarkItem temporaryTeleportMarkItem = (TemporaryTeleportMarkItem)Holder;
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(temporaryTeleportMarkItem.IsServerDisable);
		}
	}

	protected override MarkItemChildIconHandle CreateChildIconHandle(IMarkItemComponentContext markComponentContext)
	{
		return new TemporaryTeleportMarkItemChildIconHandle(markComponentContext);
	}

	public void UpdateIcon()
	{
		MarkItemChildIconHandle.Update();
		MarkItemChildIconHandle.ApplyModified();
	}

	private void OnSubMapChanged(int floorIndex)
	{
		(Holder as TemporaryTeleportMarkItem)?.UpdateMultiMapFloorSelectedState();
	}
}
