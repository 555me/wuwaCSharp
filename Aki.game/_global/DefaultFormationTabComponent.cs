using System;
using Cysharp.Threading.Tasks;
using UnrealEngine;

internal sealed class DefaultFormationTabComponent : IFormationTabComponent
{
	private readonly TabComponentWithTitle<EditFormationTabItem> Component;

	public DefaultFormationTabComponent(UUIItem uiItem, CommonTabComponentData<EditFormationTabItem> data)
	{
		Component = new TabComponentWithTitle<EditFormationTabItem>(uiItem, data);
	}

	public void Destroy()
	{
		Component.Destroy();
	}

	public UniTask RefreshTabItemAsync(int length)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return Component.RefreshTabItemAsync(length);
	}

	public void SelectToggleByIndex(int index, bool bIgnored = false)
	{
		Component.SelectToggleByIndex(index, bIgnored);
	}

	public int GetSelectedIndex()
	{
		return Component.GetSelectedIndex();
	}

	public void ScrollToToggleByIndex(int index)
	{
		Component.ScrollToToggleByIndex(index);
	}

	public EditFormationTabItem? GetTabItemByIndex(int index)
	{
		return Component.GetTabItemByIndex(index);
	}

	public void RefreshTitleByIndex(int index)
	{
		Component.RefreshTitleByIndex(index);
	}

	public void SetCanChange(Func<int, bool> callback)
	{
		Component.SetCanChange(callback);
	}
}
