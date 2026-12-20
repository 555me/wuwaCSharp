using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class ArchipelagoExpComponent : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.ShowTextNew("NewFederationCurrentLevelExp_Text");
		}
	}

	public void SetProgress(int current, int target, bool isMax)
	{
		if (isMax)
		{
			GetSprite(1).SetFillAmount(1f);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "NewFederationLevelMax_Text");
			return;
		}
		GetSprite(1).SetFillAmount((target > 0) ? MathUtils.Instance.Clamp((float)current / (float)target, 0f, 1f) : 0f);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "NewFederationExp_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { current, target }));
	}

	public void SetLevel(int level)
	{
		GetArtText(0).SetText(level.ToString());
	}
}
