using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class AdamSmasherLockBtnPanel : UiPanelBase
{
	private enum ELockBtnItemComponent
	{
		LockIcon,
		Txt,
		Button
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "AdamChallenge_Lock");
		GetItem(2).SetUIActive(false);
	}
}
