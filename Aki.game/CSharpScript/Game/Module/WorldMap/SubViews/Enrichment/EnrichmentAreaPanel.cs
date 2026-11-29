using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Enrichment;

public class EnrichmentAreaPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int EnrichmentAreaPanel = 0;
	}

	private EnrichmentAreaItem? SelectedMarkItem;

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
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
		LayoutContext?.SetConfirmBtnActive(active: false);
		WorldMapSecondaryUiContext? layoutContext = LayoutContext;
		if (layoutContext != null)
		{
			UUIButtonComponent? delButton = layoutContext.DelButton;
			if (delButton != null)
			{
				((ULGUIBehaviour)delButton).RootUIComp.Get().SetUIActive(true);
			}
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length != 0 && param[0] is EnrichmentAreaItem enrichmentAreaItem)
		{
			SelectedMarkItem = enrichmentAreaItem;
			LayoutContext.MarkItem = enrichmentAreaItem;
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonEnableClickByTeleportState(LayoutContext);
			MapMark markConfig = SelectedMarkItem.MarkConfig;
			string markTitle = markConfig.MarkTitle;
			string item = MapConfig.Instance?.GetLocalText(SelectedMarkItem.GetEnrichmentItemNameId());
			LguiUtil.Instance.SetLocalTextNew(GetText(1), markTitle, new _003C_003Ez__ReadOnlySingleElementList<object>(item));
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByServerMarkItem(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			markConfig = SelectedMarkItem.MarkConfig;
			string markDesc = markConfig.MarkDesc;
			LguiUtil.Instance.SetLocalTextNew(GetText(4), markDesc, new _003C_003Ez__ReadOnlySingleElementList<object>(item));
			SetSpriteByPath(SelectedMarkItem.IconPath, GetSprite(0), setSize: false);
			UpdateRightDownIconActive();
			UpdateTopRightIconByTeleportState();
			UpdateQuickGotoActive(showGoto: true);
		}
	}

	protected override void HandleTrack()
	{
		if (LayoutContext.MarkItem is EnrichmentAreaItem enrichmentAreaItem)
		{
			CheckAndShowCrossMapTips(enrichmentAreaItem);
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("markId", enrichmentAreaItem.MarkId);
			buffer[1] = ("IsTracked", enrichmentAreaItem.IsTracked);
			MapLogger.Debug((ELogAuthor)64, "[地图系统]->追踪", buffer);
			MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
			{
				MarkType = enrichmentAreaItem.MarkType,
				MarkId = enrichmentAreaItem.MarkId,
				Track = !enrichmentAreaItem.IsTracked,
				TrackMode = ETrackMapMarkMode.Local
			});
			Close();
		}
	}

	protected override void OnDelBtnClick()
	{
		if (SelectedMarkItem != null)
		{
			MapController.Instance.RequestTrackEnrichmentArea();
			Close();
		}
	}
}
