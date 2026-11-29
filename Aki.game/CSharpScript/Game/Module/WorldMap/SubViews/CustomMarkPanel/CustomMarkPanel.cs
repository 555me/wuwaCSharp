using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark.Misc;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.CustomMarkPanel;

public class CustomMarkPanel : WorldMapSecondaryUiLayoutB
{
	public static class EComponents
	{
		public const int CustomMarkPanel = 0;
	}

	private const int CUSTOM_MARK_PANEL_WIDTH = 778;

	private const int CUSTOM_MARK_PANEL_HEIGHT = 592;

	public static readonly FVector2D PanelSize = new FVector2D(778f, 592f);

	private List<MarkIconOption>? MarkIconOptions;

	private CustomMarkItem? SelectedMarkItem;

	private bool TrackState;

	private ECustomMarkPanelMode CustomMarkMode;

	public override string GetResourceId()
	{
		return "UiItem_CustomMarkPanel_Prefab";
	}

	protected override void OnStart()
	{
		base.OnStart();
		MarkIconOptions = new List<MarkIconOption>();
		CreateMarkIconOptions();
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length >= 2 && param[0] is CustomMarkItem customMarkItem)
		{
			object obj = param[1];
			ECustomMarkPanelMode eCustomMarkPanelMode = ((obj is ECustomMarkPanelMode eCustomMarkPanelMode2) ? eCustomMarkPanelMode2 : ((obj is int num) ? ((ECustomMarkPanelMode)num) : ECustomMarkPanelMode.Create));
			ECustomMarkPanelMode eCustomMarkPanelMode3 = eCustomMarkPanelMode;
			if (LayoutContext != null)
			{
				LayoutContext.MarkItem = customMarkItem;
			}
			CustomMarkMode = eCustomMarkPanelMode3;
			customMarkItem.IsCreated = eCustomMarkPanelMode3 == ECustomMarkPanelMode.Modify;
			SelectedMarkItem = customMarkItem;
			LayoutContext.TakeAction = false;
			UpdatePanel();
			SetSpriteByPath(SelectedMarkItem.IconPath, GetSprite(0), setSize: false);
			int markCountByType = MapModel.Instance.GetMarkCountByType(EMarkType.Custom);
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText($"{markCountByType}/{WorldMapModel.Instance.CustomMarkSize}", true);
			}
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIActive(true);
			}
			RightConfirmBtn?.SetUiActive(visibility: true);
			LeftConfirmBtn?.SetUiActive(visibility: true);
			MiddleCenterBtn?.SetUiActive(visibility: false);
			SelectOptionChecked(customMarkItem);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "CustomeMark");
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "CustomeMarkTip");
		}
	}

	public void SelectOptionChecked(CustomMarkItem selectedMarkItem)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (MarkIconOptions == null || MarkIconOptions.Count == 0)
		{
			return;
		}
		if (CustomMarkMode == ECustomMarkPanelMode.Modify)
		{
			foreach (MarkIconOption markIconOption in MarkIconOptions)
			{
				Nullable config = markIconOption.Config;
				object obj;
				if (!config.HasValue)
				{
					obj = null;
				}
				else
				{
					CustomMark valueOrDefault = config.GetValueOrDefault();
					obj = valueOrDefault.MarkPic;
				}
				if ((string?)obj == selectedMarkItem.IconPath)
				{
					markIconOption.SetToggleChecked();
					return;
				}
			}
		}
		MarkIconOptions[0].SetToggleChecked();
	}

	private void UpdatePanel()
	{
		switch (CustomMarkMode)
		{
		case ECustomMarkPanelMode.Create:
		{
			string text = ConfigMultiTextLang.GetLocalTextNew("Text_Add_Text", (string)null) ?? "";
			RightConfirmBtn?.SetText(text);
			RightConfirmBtn?.SetEnableClick(state: true);
			break;
		}
		case ECustomMarkPanelMode.Modify:
		{
			MarkItem markItem = MarkUiUtils.FindNearbyValidGotoMark(Map, SelectedMarkItem);
			RightConfirmBtn?.SetEnableClick(TeleportModel.Instance.AllowTeleportByUi && markItem != null);
			RightConfirmBtn?.TrySetLocalTextNew("MapMarkQuickTransfer_Text");
			break;
		}
		}
		bool flag = CustomMarkMode == ECustomMarkPanelMode.Create;
		SetDelBtnActive(!flag);
		LeftConfirmBtn?.SetEnableClick(!flag);
		UpdateTrackButton(SelectedMarkItem?.IsTracked ?? false);
	}

	protected override void OnRightConfirmBtnClick(int index)
	{
		WorldMapSecondaryUiContext? layoutContext = LayoutContext;
		if (layoutContext != null && layoutContext.TakeAction)
		{
			return;
		}
		switch (CustomMarkMode)
		{
		case ECustomMarkPanelMode.Create:
			MapController.Instance.RequestCreateCustomMark(SelectedMarkItem.TrackPosition, SelectedMarkItem.ConfigId);
			LayoutContext.TakeAction = true;
			Close();
			break;
		case ECustomMarkPanelMode.Modify:
		{
			MarkItem markItem = MarkUiUtils.FindNearbyValidGotoMark(Map, SelectedMarkItem);
			if (markItem != null)
			{
				MarkUiUtils.QuickGotoTeleport(SelectedMarkItem, markItem, Close);
			}
			break;
		}
		}
	}

	protected override void OnLeftConfirmBtnClick(int index)
	{
		WorldMapSecondaryUiContext? layoutContext = LayoutContext;
		if (layoutContext == null || !layoutContext.TakeAction)
		{
			CheckAndShowCrossMapTips(SelectedMarkItem);
			MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
			{
				MarkType = SelectedMarkItem.MarkType,
				MarkId = SelectedMarkItem.MarkId,
				Track = !TrackState,
				TrackMode = ETrackMapMarkMode.Remote
			});
			LayoutContext.TakeAction = true;
			TrackState = !TrackState;
			Close();
		}
	}

	protected override void OnDelBtnClick()
	{
		WorldMapSecondaryUiContext? layoutContext = LayoutContext;
		if (layoutContext == null || !layoutContext.TakeAction)
		{
			if (CustomMarkMode == ECustomMarkPanelMode.Modify)
			{
				MapController.Instance.RequestRemoveMapMarks(EMarkType.Custom, new List<int> { SelectedMarkItem.MarkId });
			}
			LayoutContext.TakeAction = true;
			Close();
		}
	}

	private void UpdateTrackButton(bool isTracked)
	{
		TrackState = isTracked;
		string text = ConfigMultiTextLang.GetLocalTextNew(TrackState ? "Text_InstanceDungeonEntranceCancelTrack_Text" : "Text_InstanceDungeonEntranceTrack_Text", (string)null) ?? "";
		LeftConfirmBtn?.SetText(text);
	}

	private void SetConfigId(int configId, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			if (!SelectedMarkItem.IsNewCustomMarkItem)
			{
				MapController.Instance.RequestMapMarkReplace(SelectedMarkItem.MarkId, configId);
			}
			SelectedMarkItem.SetConfigId(configId);
			SetSpriteByPath(SelectedMarkItem.IconPath, GetSprite(0), setSize: false);
		}
	}

	private void CreateMarkIconOptions()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<CustomMark> readOnlyList = WorldMapConfig.Instance?.GetCustomMarks();
		if (readOnlyList == null)
		{
			return;
		}
		foreach (CustomMark item3 in readOnlyList)
		{
			CustomMark configMark = item3;
			UUIItem item = LguiUtil.Instance.CopyItem(GetItem(6), (USceneComponent?)(object)GetItem(4));
			MarkIconOption markIconOption = new MarkIconOption();
			markIconOption.Initialize(item, GetItem(4), configMark);
			if (CustomMarkMode == ECustomMarkPanelMode.Create && MarkIconOptions.Count == 0)
			{
				markIconOption.SetToggleChecked();
			}
			if (CustomMarkMode == ECustomMarkPanelMode.Modify && SelectedMarkItem?.IconPath == configMark.MarkPic)
			{
				markIconOption.SetToggleChecked();
			}
			markIconOption.SetOnclick((EToggleState state) =>
			{
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				SetConfigId(configMark.MarkId, state);
			});
			MarkIconOptions.Add(markIconOption);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnAfterShowWorldMapSecondaryUi()
	{
		base.OnAfterShowWorldMapSecondaryUi();
		EventSystem.Instance.Emit(EEventName.OnMapCustomMarkPanelShow);
	}

	protected override void OnRefreshPanel(MarkItem? param)
	{
		if (param is CustomMarkItem selectedMarkItem)
		{
			SelectedMarkItem = selectedMarkItem;
			if (SelectedMarkItem != null)
			{
				LayoutContext.MarkItem = SelectedMarkItem;
			}
			CustomMarkItem? selectedMarkItem2 = SelectedMarkItem;
			CustomMarkMode = ((selectedMarkItem2 != null && selectedMarkItem2.IsCreated) ? ECustomMarkPanelMode.Modify : ECustomMarkPanelMode.Create);
			UpdatePanel();
		}
	}

	static CustomMarkPanel()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}
}
