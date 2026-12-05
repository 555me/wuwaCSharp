using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.HonamiPanel;

public class HonamiScanItemPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int HonamiScanItemPanel = 0;
	}

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	protected override void OnStart()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(16);
		if (verticalLayout != null)
		{
			((UActorComponent)verticalLayout).SetActive(false, false);
		}
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(7);
		if (verticalLayout2 != null)
		{
			((ULGUIBehaviour)verticalLayout2).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIVerticalLayout? verticalLayout3 = GetVerticalLayout(5);
		if (verticalLayout3 != null)
		{
			((ULGUIBehaviour)verticalLayout3).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		base.OnStart();
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length != 0 && param[0] is HonamiScanItemMarkItem markItem)
		{
			LayoutContext.MarkItem = markItem;
			UpdateEnableFastMoveLayout();
			UpdateMultiMap();
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateIconByServerMarkItem(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByServerMarkItem(LayoutContext);
			UpdateTitle();
			UpdateDescription();
			UpdateTopRightIconActive();
		}
	}

	protected override void UpdateEnableFastMoveLayout()
	{
		LayoutContext?.SetConfirmBtnActive(active: false);
		LayoutContext?.SetConfirmBtnEnableClick(state: false);
		UpdateQuickGotoActive(showGoto: true);
	}

	private void UpdateDescription()
	{
		if (LayoutContext.MarkItem is HonamiScanItemMarkItem honamiScanItemMarkItem)
		{
			UUIText? descriptionText = LayoutContext.DescriptionText;
			if (descriptionText != null)
			{
				descriptionText.ShowTextNew(honamiScanItemMarkItem.GetDescriptionText());
			}
		}
	}

	private void UpdateTitle()
	{
		if (LayoutContext.MarkItem is HonamiScanItemMarkItem honamiScanItemMarkItem)
		{
			UUIText? title = LayoutContext.Title;
			if (title != null)
			{
				title.SetText(honamiScanItemMarkItem.GetTitleText(), true);
			}
		}
	}
}
