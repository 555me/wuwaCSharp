using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityNewPlayerSupportStartupView : UiViewBase
{
	private static class EComponentType
	{
		public const int CloseBtn = 0;
	}

	public ActivityNewPlayerSupportStartupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIButtonComponent)) };
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnCloseBtnClick)) };
	}

	protected override void OnBeforeShow()
	{
		ActivityNewPlayerSupportData? activityData = ActivityNewPlayerSupportController.Instance.ActivityData;
		SplashScreenController.Instance.FinishCurTask(ESplashScreenSourceModuleType.NewPlayerSupport);
		activityData.RecordActivityFirstShow();
		activityData.AlreadyStartView = true;
	}

	private void OnCloseBtnClick()
	{
		GotoActivityViewAndCloseSelf();
	}

	private void GotoActivityViewAndCloseSelf()
	{
		CloseMe();
		int id = ActivityNewPlayerSupportController.Instance.ActivityData.Id;
		if (id != 0)
		{
			ActivityController.Instance.OpenActivityById(id);
		}
	}
}
