using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class RoleNewJoinTipView : UiViewBase
{
	public RoleNewJoinTipView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>();
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnAfterPlayStartSequence()
	{
		int num = (int)(OpenParam ?? ((object)0));
		UiManager.Instance.CloseAndOpenView(ViewInfo.Name, EUiViewName.RoleNewJoinView, num);
	}
}
