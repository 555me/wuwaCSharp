using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.GreatSword;

public class GreatSwordMarkTargetListPanel
{
	private GenericLayoutAdd<GreatSwordMarkTargetListItemPanel>? TargetListLayout;

	public void Initialize(UUILayoutBase rootLayout)
	{
		TargetListLayout = new GenericLayoutAdd<GreatSwordMarkTargetListItemPanel>(rootLayout, OnLayoutRefresh);
	}

	private ILayoutItem<GreatSwordMarkTargetListItemPanel> OnLayoutRefresh(object data, UUIItem uiItem, int index, int originalItemIndex)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GreatSwordMarkTargetListItemPanel greatSwordMarkTargetListItemPanel = new GreatSwordMarkTargetListItemPanel();
		UniTaskExtensions.Forget(greatSwordMarkTargetListItemPanel.CreateThenShowByActorAsync(((UActorComponent)uiItem).GetOwner()));
		return new LayoutItem<GreatSwordMarkTargetListItemPanel>
		{
			Key = data,
			Value = greatSwordMarkTargetListItemPanel
		};
	}

	public GreatSwordMarkTargetListItemPanel AddItemByKey(string key)
	{
		if (TargetListLayout?.GetLayoutItemByKey(key) is GreatSwordMarkTargetListItemPanel result)
		{
			return result;
		}
		TargetListLayout?.AddItemToLayout(new object[1] { key });
		GreatSwordMarkTargetListItemPanel greatSwordMarkTargetListItemPanel = TargetListLayout?.GetLayoutItemByKey(key) as GreatSwordMarkTargetListItemPanel;
		greatSwordMarkTargetListItemPanel?.SetState(completed: false);
		return greatSwordMarkTargetListItemPanel;
	}

	public void Clear()
	{
		TargetListLayout?.ClearChildren();
	}
}
