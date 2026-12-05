using CSharpScript.Game.Ui;
using UnrealEngine;

public class UiNavigationView : UiPanelBase
{
	protected string ViewName;

	protected override void OnBeforeShowImplement()
	{
		InitData();
	}

	protected override void OnAfterShowImplement()
	{
		AfterActive();
	}

	protected bool FindDefault()
	{
		return true;
	}

	protected virtual void AfterActive()
	{
	}

	protected override void OnBeforeDestroyImplement()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null && ((UnrealObject)rootItem).IsValid())
		{
			SetActive(visibility: false);
		}
	}

	private void InitData()
	{
		ViewName = GetRootItem().GetDisplayName();
	}
}
