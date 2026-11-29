using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class TeleportMarkItemView : ConfigMarkItemView
{
	public TeleportMarkItemView(TeleportMarkItem holder)
		: base(holder)
	{
	}

	public override void RegisterEvents()
	{
		EventSystem.Instance.Add(EEventName.OnMarkItemShowStateChange, (Delegate)new Action<int>(OnMarkItemStateChange));
		EventSystem.Instance.Add<int>(EEventName.WorldMapSelectMultiMap, OnSubMapChanged);
		EventSystem.Instance.Add(EEventName.UnlockTeleport, (Delegate)new Action<int>(OnUnlockTeleport));
	}

	public override void UnRegisterEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnMarkItemShowStateChange, (Delegate)new Action<int>(OnMarkItemStateChange));
		EventSystem.Instance.Remove(EEventName.WorldMapSelectMultiMap, (Delegate)new Action<int>(OnSubMapChanged));
		EventSystem.Instance.Remove(EEventName.UnlockTeleport, (Delegate)new Action<int>(OnUnlockTeleport));
	}

	protected override void OnViewRefresh()
	{
		Refresh();
	}

	private void Refresh()
	{
		UpdateMultiMapFloorSelectState(isForceUpdate: true);
		OnIconPathChanged(Holder.IconPath);
	}

	protected override void OnSafeUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		UpdateMultiMapFloorSelectState();
	}

	protected override void OnSubMapChanged(int subMapId)
	{
		TeleportMarkItem teleportMarkItem = (TeleportMarkItem)Holder;
		teleportMarkItem.IsSelectThisFloor = teleportMarkItem.GetMultiMapId() == subMapId;
		OnIconPathChanged(teleportMarkItem.IconPath);
	}

	private void OnUnlockTeleport(int markId)
	{
		if (Holder.MarkId == markId)
		{
			OnIconPathChanged(Holder.IconPath);
		}
	}

	private void OnMarkItemStateChange(int markId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		IMarkShowState markExtraShowState = MapModel.Instance.GetMarkExtraShowState(Holder.MarkId);
		((UUIItem)GetSprite(2)).SetUIActive((int)markExtraShowState.ShowFlag == 2);
	}

	public override void OnIconPathChanged(string iconPath)
	{
		UUISprite sprite = GetSprite(1);
		LoadIcon(sprite, iconPath);
		MarkItemChildIconHandle.Update();
		MarkItemChildIconHandle.ApplyModified();
	}

	protected override void OnSelectedStateChange(bool newState)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if (newState && (int)MapModel.Instance.GetMarkExtraShowState(Holder.MarkId).ShowFlag == 2)
		{
			if (MapModel.Instance.IsMarkForbidGravityTeleport(Holder.MarkId, Holder.MarkType))
			{
				GenericPromptController.Instance.ShowPromptByCode("MultiModeCannotTeleport");
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsById("Map_TeleportMark_Disable_Tips");
			}
		}
	}

	protected override MarkItemChildIconHandle CreateChildIconHandle(IMarkItemComponentContext markComponentContext)
	{
		return new TeleportMarkItemChildIconHandle(markComponentContext);
	}
}
