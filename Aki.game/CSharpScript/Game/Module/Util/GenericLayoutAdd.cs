using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class GenericLayoutAdd<T> : GenericLayoutAddBase where T : UiPanelBase
{
	private readonly TLayoutRefresh<T>? RefreshFunction;

	public GenericLayoutAdd(UUILayoutBase layout, TLayoutRefresh<T> refreshFunction)
		: base(layout)
	{
		RefreshFunction = refreshFunction;
	}

	public void AddItemToLayout(object[] dataList, int hierarchyIndex = 0)
	{
		if (!OriginalItemMap.TryGetValue(hierarchyIndex, out UUIItem value))
		{
			Log.Instance.Error((ELogModule)72, (ELogAuthor)10, "查找不到对应HierarchyIndex的UIItem", default(ReadOnlySpan<(string, object)>));
			return;
		}
		value.SetUIActive(true);
		if (!ItemMap.TryGetValue(hierarchyIndex, out Dictionary<object, UiPanelBase> value2))
		{
			value2 = new Dictionary<object, UiPanelBase>();
			ItemMap[hierarchyIndex] = value2;
		}
		int i = 0;
		for (int num = dataList.Length; i < num; i++)
		{
			UUIItem val = LguiUtil.Instance.CopyItem(value, (USceneComponent?)(object)GetRootUiItem());
			ILayoutItem<T> layoutItem = RefreshFunction(dataList[i], val, i, hierarchyIndex);
			value2[layoutItem.Key] = layoutItem.Value;
			CopyListItem.Add(val);
		}
		value.SetUIActive(false);
	}
}
