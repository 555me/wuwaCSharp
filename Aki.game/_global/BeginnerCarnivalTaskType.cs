using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BeginnerCarnivalTaskType : UiPanelBase
{
	private int TypeId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBtn)) };
	}

	public void RefreshItem(int typeId)
	{
		TypeId = typeId;
		(int, int) progress = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData().GetProgress(TypeId);
		bool flag = progress.Item1 == progress.Item2;
		((UUIItem)GetText(1)).SetUIActive(!flag);
		GetItem(2).SetUIActive(flag);
		if (!flag)
		{
			GetText(1).SetText("<color=#f5cf47>" + progress.Item1 + "</color>/" + progress.Item2, true);
		}
		RedDotController.Instance.BindRedDot(ERedDotName.BeginnerCarnivalTaskTabRedDot, GetItem(3), null, TypeId);
		EventSystem.Instance.Emit(EEventName.RefreshBeginnerCarnivalTask, TypeId);
	}

	private void OnClickBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.BeginnerCarnivalTaskView, TypeId);
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.BeginnerCarnivalTaskTabRedDot, GetItem(3), TypeId);
	}
}
