using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Fishing;

public class WorldMapFishingDockSecondaryPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int FishingDock = 0;
	}

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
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
		if (param.Length != 0 && param[0] is ConfigMarkItem markItem)
		{
			LayoutContext.MarkItem = markItem;
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonEnableClickByTeleportState(LayoutContext);
			UpdateConfirmButton();
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateDesc(LayoutContext);
			UpdateMultiMap();
			UpdateQuickGotoActive(showGoto: false);
		}
	}

	private void UpdateConfirmButton()
	{
		if (FishingModel.Instance.IsOnShipVehicle())
		{
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithTrackStyle(LayoutContext);
		}
		else
		{
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
		}
	}

	protected override void OnConfirmBtnClick(int index)
	{
		if (FishingModel.Instance.IsOnShipVehicle())
		{
			HandleTrack();
		}
		else
		{
			HandleTeleport();
		}
	}
}
