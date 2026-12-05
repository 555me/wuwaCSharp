using System;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.HonamiPanel;

public class HonamiScanMachinePanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int HonamiScanMachinePanel = 0;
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
		if (param.Length != 0 && param[0] is HonamiScanMarkItem honamiScanMarkItem)
		{
			LayoutContext.MarkItem = honamiScanMarkItem;
			UpdateConfirmButtonEnableClickByTeleportState();
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.ShowTextNew(honamiScanMarkItem.GetLocaleDesc());
			}
			UpdateMultiMap();
			UpdateTopRightIconByTeleportState();
			bool flag = UpdateQuickGoto();
			LayoutContext?.SetConfirmBtnActive(!flag);
		}
	}

	private void UpdateConfirmButtonEnableClickByTeleportState()
	{
		HonamiScanMarkItem honamiScanMarkItem = LayoutContext.MarkItem as HonamiScanMarkItem;
		LayoutContext?.SetConfirmBtnEnableClick(honamiScanMarkItem == null || !honamiScanMarkItem.IsLocked);
	}

	protected override void HandleTeleportAndTrack()
	{
		if (!HandleTeleport())
		{
			HandleTrack();
		}
	}

	protected override bool HandleTeleport()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (!(LayoutContext.MarkItem is HonamiScanMarkItem { IsLocked: false } honamiScanMarkItem))
		{
			return false;
		}
		HonamiStoryConfig instance = HonamiStoryConfig.Instance;
		Nullable val;
		if (instance == null)
		{
			val = null;
		}
		else
		{
			int id;
			if (honamiScanMarkItem == null)
			{
				id = 0;
			}
			else
			{
				MapMark value = honamiScanMarkItem.MarkConfig.Value;
				id = value.EntityConfigId;
			}
			val = instance.GetScanMachineById(id);
		}
		Nullable val2 = val;
		if (!val2.HasValue)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("markId", honamiScanMarkItem.MarkId);
			buffer[1] = ("IsTracked", honamiScanMarkItem.IsTracked);
			MapLogger.Debug((ELogAuthor)87, "[地图系统]->传送失败,找不到传送配置", buffer);
			return false;
		}
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("markId", honamiScanMarkItem.MarkId);
		buffer2[1] = ("IsTracked", honamiScanMarkItem.IsTracked);
		MapLogger.Debug((ELogAuthor)87, "[地图系统]->传送", buffer2);
		HonamiStoryController.Instance.SetHonamiStoryLoadingInfoByTimingOnly(EHonamiStoryLoadingTimingType.MapPointTransfer);
		WorldMapController instance2 = WorldMapController.Instance;
		HonamiStoryScanMachine value2 = val2.Value;
		instance2.TryTeleportByEntityId(value2.InstEntityTeleportId);
		return true;
	}
}
