using System.Collections.Generic;
using CSharpScript.Game.Module.GenericPrompt.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DangoAbyssNpcTips : GenericPromptFloatTipsBase
{
	public DangoAbyssNpcTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void SetMainText(params IReadOnlyList<object?> param)
	{
		if (Data.MainTextObj != null)
		{
			LguiUtil.Instance.SetLocalTextNew(ExtraText, Data.MainTextObj.TextKey);
			((UUIItem)ExtraText).SetUIActive(true);
		}
	}

	protected override void SetExtraText(params IReadOnlyList<object?> param)
	{
	}
}
