using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlOutBackpackFocusMap
{
	private readonly Dictionary<UUIItem, DangoBrawlOutBackpackItemBase> Map = new Dictionary<UUIItem, DangoBrawlOutBackpackItemBase>();

	public void Bind(DangoBrawlOutBackpackItemBase item)
	{
		UUIItem rootItem = item.GetRootItem();
		if (rootItem != null)
		{
			Map[rootItem] = item;
		}
	}

	public void Clear()
	{
		Map.Clear();
	}

	public DangoBrawlOutBackpackItemBase? TryFindFocusItem()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		TsUiNavigationBehaviorListener? currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		UUIItem val = ((currentNavigationFocusListener != null) ? ((ULGUIBehaviour)currentNavigationFocusListener).RootUIComp.Get() : null);
		if (val == null)
		{
			return null;
		}
		if (!Map.TryGetValue(val, out DangoBrawlOutBackpackItemBase value))
		{
			return null;
		}
		return value;
	}
}
