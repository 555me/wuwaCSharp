using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.TeleportPanel;

public class TeleportPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int TeleportPanel = 0;
	}

	private TeleportMarkItem? SelectedMarkItem;

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.UnlockTeleport, (Delegate)new Action<int>(EventUnlockTeleport));
		base.OnBeforeShow();
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.UnlockTeleport, (Delegate)new Action<int>(EventUnlockTeleport));
		base.OnBeforeHide();
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(5);
		if (verticalLayout2 != null)
		{
			((ULGUIBehaviour)verticalLayout2).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length != 0 && param[0] is TeleportMarkItem teleportMarkItem)
		{
			SelectedMarkItem = teleportMarkItem;
			LayoutContext.MarkItem = teleportMarkItem;
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonEnableClickByTeleportState(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.ShowTextNew(SelectedMarkItem.GetLocaleDesc());
			}
			UpdateMultiMap();
			UpdateTopRightIconByTeleportState();
			bool flag = UpdateQuickGoto();
			LayoutContext?.SetConfirmBtnActive(!flag);
		}
	}

	private void EventUnlockTeleport(int teleportId)
	{
		if (teleportId == SelectedMarkItem?.MarkConfigId)
		{
			Close();
		}
	}
}
