using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class PopupComponentRecommendTip : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite))
		};
	}

	public void SetTextChangeColor(bool bUseChange)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(1);
		bool flag = bUseChange;
		Nullable val = ((UUIItem)GetSprite(1)).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
	}

	public void SetDescriptionByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, args);
	}

	public void SetDescriptionByText(string text)
	{
		GetText(0).SetText(text, true);
	}
}
