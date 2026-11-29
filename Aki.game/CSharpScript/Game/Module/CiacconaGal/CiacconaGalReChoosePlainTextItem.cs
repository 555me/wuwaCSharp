using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalReChoosePlainTextItem : UiPanelBase
{
	public class EPlainTextComponentDefine
	{
		public const int Text = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(string text)
	{
		if (!StringUtils.IsEmpty(text))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), text);
		}
	}
}
