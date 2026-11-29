using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlEventTipsItem : UiPanelBase
{
	private enum EComponents
	{
		TexIcon,
		TxtTitle,
		TxtDesc
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(int eventId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlShopEvt value = DangoBrawlConfig.Instance.GetShopEvtConfigById(eventId).Value;
		SetTextureByPath(value.Icon, GetTexture(0));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.Desc);
	}
}
