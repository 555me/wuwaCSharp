using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GreatSwordOpenTipsView : UiViewBase
{
	public GreatSwordOpenTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		object? openParam = OpenParam;
		IGreatSwordChallenge val = (IGreatSwordChallenge)((openParam is IGreatSwordChallenge) ? openParam : null);
		if (val != null)
		{
			if (!string.IsNullOrEmpty(val.MainText))
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(0), val.MainText);
			}
			if (!string.IsNullOrEmpty(val.SubText))
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(1), val.SubText);
			}
		}
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
