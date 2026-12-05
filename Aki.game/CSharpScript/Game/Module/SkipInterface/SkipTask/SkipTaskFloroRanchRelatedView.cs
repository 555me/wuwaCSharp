using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskFloroRanchRelatedView : global::SkipTask
{
	private enum EFloroRanchViewDefine
	{
		MainView = 1,
		TechView,
		SelectDungeon,
		HandBook
	}

	private readonly Action<EUiViewName> OpenView;

	public SkipTaskFloroRanchRelatedView()
	{
		OpenView = (EUiViewName viewName) =>
		{
			if (!CheckViewExistAndReset(viewName))
			{
				UiManager.Instance.OpenView(viewName);
			}
		};
	}

	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		_ = (string)data[1];
		_ = (string)data[2];
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData();
		if (activityData == null || !activityData.IsUnLock())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ActivityLock");
			return;
		}
		switch (int.Parse(s))
		{
		case 1:
			OpenView(EUiViewName.FloroRanchMainView);
			break;
		case 2:
			OpenView(EUiViewName.FloroRanchMainView);
			OpenView(EUiViewName.FloroRanchTechnologyView);
			break;
		case 3:
			OpenView(EUiViewName.FloroRanchMainView);
			OpenView(EUiViewName.FloroRanchDungeonSelectView);
			break;
		case 4:
			OpenView(EUiViewName.FloroRanchMainView);
			OpenView(EUiViewName.FloroRanchHandBookView);
			break;
		}
		Finish();
	}

	private bool CheckViewExistAndReset(EUiViewName viewName)
	{
		if (UiManager.Instance.IsViewOpen(viewName))
		{
			return true;
		}
		if (UiManager.Instance.GetViewByName(viewName) != null)
		{
			UiManager.Instance.NormalResetToView(viewName);
			return true;
		}
		return false;
	}
}
