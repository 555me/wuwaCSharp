using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public abstract class HotKeyItem : UiPanelBase
{
	public abstract List<HotKeyComponent?> GetHotKeyComponentArray();

	public void Clear()
	{
		OnClear();
	}

	protected virtual void OnClear()
	{
	}
}
