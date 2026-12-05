using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.DectetorPanel;

public class DetectorPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int DetectorPanel = 0;
	}

	private TreasureBoxDetectorMarkItem? SelectedMarkItem;

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(5);
		if (verticalLayout2 != null)
		{
			((ULGUIBehaviour)verticalLayout2).RootUIComp.Get().SetUIActive(false);
		}
		WorldMapSecondaryUiContext? layoutContext = LayoutContext;
		if (layoutContext != null)
		{
			UUIButtonComponent? delButton = layoutContext.DelButton;
			if (delButton != null)
			{
				((ULGUIBehaviour)delButton).RootUIComp.Get().SetUIActive(true);
			}
		}
		LayoutContext?.SetConfirmBtnActive(active: false);
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length != 0 && param[0] is TreasureBoxDetectorMarkItem treasureBoxDetectorMarkItem)
		{
			SelectedMarkItem = treasureBoxDetectorMarkItem;
			LayoutContext.MarkItem = treasureBoxDetectorMarkItem;
			int valueOrDefault = ConfigCommonParamById.GetIntConfig("TreasureBoxDetectionMaxNum").GetValueOrDefault();
			int markCountByType = MapModel.Instance.GetMarkCountByType(EMarkType.TreasureBoxDetector);
			string text = StringUtils.Format("{0}{1}/{2}", new string[3]
			{
				SelectedMarkItem.GetTitleText() ?? "",
				markCountByType.ToString(),
				valueOrDefault.ToString()
			});
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
			UUIText? descriptionText = LayoutContext.DescriptionText;
			if (descriptionText != null)
			{
				descriptionText.SetText(treasureBoxDetectorMarkItem.GetDescText() ?? "", true);
			}
			SetSpriteByPath(SelectedMarkItem.IconPath, GetSprite(0), setSize: false);
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithTrackStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			UpdateQuickGotoActive(showGoto: true);
		}
	}

	protected override void HandleTrack()
	{
		if (LayoutContext.MarkItem is TreasureBoxDetectorMarkItem treasureBoxDetectorMarkItem)
		{
			CheckAndShowCrossMapTips(treasureBoxDetectorMarkItem);
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("markId", treasureBoxDetectorMarkItem.MarkId);
			buffer[1] = ("IsTracked", treasureBoxDetectorMarkItem.IsTracked);
			MapLogger.Debug((ELogAuthor)64, "[地图系统]->追踪", buffer);
			MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
			{
				MarkType = treasureBoxDetectorMarkItem.MarkType,
				MarkId = treasureBoxDetectorMarkItem.MarkId,
				Track = !treasureBoxDetectorMarkItem.IsTracked,
				TrackMode = ETrackMapMarkMode.Local
			});
			Close();
		}
	}

	protected override void OnDelBtnClick()
	{
		if (SelectedMarkItem != null && SelectedMarkItem.MarkId > 0)
		{
			MapExploreToolController.Instance.RemoveTreasureBoxSlotRequest(SelectedMarkItem.MarkId);
		}
		Close();
	}
}
