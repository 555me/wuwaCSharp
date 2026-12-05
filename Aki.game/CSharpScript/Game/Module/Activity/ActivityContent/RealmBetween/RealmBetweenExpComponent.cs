using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class RealmBetweenExpComponent : UiPanelBase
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
			text.ShowTextNew("RealmBetweenCurrentLevelExp_Text");
		}
	}

	public void SetProgress(int current, int target, bool isMax)
	{
		if (isMax)
		{
			GetSprite(1).SetFillAmount(1f);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "RealmBetweenLevelMax_Text");
			return;
		}
		GetSprite(1).SetFillAmount(MathUtils.Instance.Clamp((float)current / (float)target, 0f, 1f));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "RealmBetweenExp_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { current, target }));
	}

	public void SetLevel(int level)
	{
		GetArtText(0).SetText(level.ToString());
	}
}
