using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class NewSoundTypeTagItem : UiPanelBase
{
	private enum ENodeDefine
	{
		BgSprite,
		Text
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void RefreshItem(bool isActivity)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(isActivity ? "SP_TagFrameBgOrange" : "SP_TagFrameBgYellow");
		SetSpriteByPath(resourcePath, GetSprite(0), setSize: false);
		((UUIItem)GetText(1)).SetColor(FColor.FromHex(isActivity ? "#312844" : "#232F2C"));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), isActivity ? "MaterialAcitivityTag" : "PrefabTextItem_4042540642_Text");
	}
}
