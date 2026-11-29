using System;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public abstract class RoleDevelopProjectOverviewBaseInfoPanel : UiPanelBase
{
	protected RoleDevelopData? Data;

	private Action<ERoleDevelopCategoryType>? SwitchCategoryCallback;

	public void RefreshPanel(RoleDevelopData data, bool forceRefresh = false)
	{
		Data = data;
		OnRefreshPanel(forceRefresh);
	}

	public void SetSwitchCategoryCallback(Action<ERoleDevelopCategoryType> callback)
	{
		SwitchCategoryCallback = callback;
	}

	protected void SwitchCategory(ERoleDevelopCategoryType categoryType)
	{
		SwitchCategoryCallback?.Invoke(categoryType);
	}

	protected abstract void OnRefreshPanel(bool forceRefresh);
}
