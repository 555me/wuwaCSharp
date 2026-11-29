using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityNewPlayerSupportEntranceItem : UiPanelBase
{
	private static class EEntranceComponentType
	{
		public const int EntranceBtn = 0;

		public const int EntranceText = 1;

		public const int RedDotItem = 2;
	}

	private Action? EntranceFunc;

	private ERedDotName? RedDotName;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnEntranceBtnClick)) };
	}

	protected override void OnBeforeDestroy()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(2));
			RedDotName = null;
		}
	}

	public void SetEntranceFunc(Action func)
	{
		EntranceFunc = func;
	}

	public void BindRedDot(ERedDotName redDotName)
	{
		RedDotName = redDotName;
		RedDotController.Instance.BindRedDot(redDotName, GetItem(2));
	}

	private void OnEntranceBtnClick()
	{
		EntranceFunc?.Invoke();
	}
}
