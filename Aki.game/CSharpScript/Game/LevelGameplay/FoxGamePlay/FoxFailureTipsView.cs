using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FoxGamePlay;

public class FoxFailureTipsView : UiViewBase
{
	private enum EChildCom
	{
		BtnMask = 1
	}

	private bool IsClosing;

	public FoxFailureTipsView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (1, typeof(UUIButtonComponent)) };
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickMask)) };
	}

	private void OnClickMask()
	{
		if (!IsClosing)
		{
			IsClosing = true;
			LevelLoadingController.Instance.OpenUiTransitionBlackScreen("FoxFailureTipsView");
			CloseMe();
		}
	}
}
