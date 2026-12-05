using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public abstract class HotKeyTypeBase : UiPanelBase
{
	protected bool IsMultiKeyItem;

	public void SetIsMultiKeyItem(bool isMultiKeyItem)
	{
		IsMultiKeyItem = isMultiKeyItem;
	}

	public void Clear()
	{
		OnClear();
	}

	protected virtual void OnClear()
	{
	}

	public abstract List<HotKeyComponent?> GetHotKeyComponents();

	public abstract void KeyItemNotifySetActive(bool value);
}
