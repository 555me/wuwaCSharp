using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.BoxPanel;

public class BoxPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int BoxPanel = 0;
	}

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(5);
		if (verticalLayout2 != null)
		{
			((ULGUIBehaviour)verticalLayout2).RootUIComp.Get().SetUIActive(false);
		}
		LayoutContext?.SetConfirmBtnActive(active: false);
		UUIItem? item3 = GetItem(32);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] parameters)
	{
		if (parameters.Length != 0 && parameters[0] is MarkItem markItem)
		{
			LayoutContext.MarkItem = markItem;
			WorldMapSecondaryUiLayoutHelper.UpdateIcon(LayoutContext);
			UUIText title = LayoutContext.Title;
			if (title != null)
			{
				string text;
				if (markItem is TreasureBoxMarkItem treasureBoxMarkItem)
				{
					text = treasureBoxMarkItem.GetTitleText() ?? "";
				}
				else
				{
					text = ((!(markItem is SoundBoxMarkItem soundBoxMarkItem)) ? "" : (soundBoxMarkItem.GetTitleText() ?? ""));
				}
				title.SetText(text, true);
			}
			title = LayoutContext.DescriptionText;
			if (title != null)
			{
				string text;
				if (markItem is TreasureBoxMarkItem treasureBoxMarkItem2)
				{
					text = treasureBoxMarkItem2.GetDescText() ?? "";
				}
				else
				{
					text = ((!(markItem is SoundBoxMarkItem soundBoxMarkItem2)) ? "" : (soundBoxMarkItem2.GetDescText() ?? ""));
				}
				title.SetText(text, true);
			}
		}
	}
}
