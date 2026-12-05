using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.PunishReport;

public class PunishReportTargetListPanel
{
	private GenericLayoutAdd<PunishReportTargetListItemPanel>? TargetListLayout;

	public void Initialize(UUILayoutBase rootLayout)
	{
		TargetListLayout = new GenericLayoutAdd<PunishReportTargetListItemPanel>(rootLayout, OnLayoutRefresh);
	}

	private ILayoutItem<PunishReportTargetListItemPanel> OnLayoutRefresh(object data, UUIItem uiItem, int index, int originalItemIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		PunishReportTargetListItemPanel punishReportTargetListItemPanel = new PunishReportTargetListItemPanel();
		UniTaskExtensions.Forget(punishReportTargetListItemPanel.CreateThenShowByActorAsync((uiItem != null) ? ((UActorComponent)uiItem).GetOwner() : null));
		return new LayoutItem<PunishReportTargetListItemPanel>
		{
			Key = data,
			Value = punishReportTargetListItemPanel
		};
	}

	public PunishReportTargetListItemPanel AddItemByKey(string key)
	{
		if (TargetListLayout?.GetLayoutItemByKey(key) is PunishReportTargetListItemPanel result)
		{
			return result;
		}
		TargetListLayout?.AddItemToLayout(new object[1] { key });
		PunishReportTargetListItemPanel punishReportTargetListItemPanel = TargetListLayout?.GetLayoutItemByKey(key) as PunishReportTargetListItemPanel;
		punishReportTargetListItemPanel.SetDescTxt("");
		punishReportTargetListItemPanel.SetNumTxt("");
		punishReportTargetListItemPanel.SetState(EPunishReportTargetListItemPanelState.Lock);
		return punishReportTargetListItemPanel;
	}

	public void Clear()
	{
		TargetListLayout?.ClearChildren();
	}
}
