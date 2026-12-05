using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInfoFactionItem : UiPanelBase
{
	private class EComponent
	{
		public const int TexIcon = 0;

		public const int TxtTitle01 = 1;

		public const int TxtTitle02 = 2;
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

	public void Refresh(SolarSchoolInfoFactionData data)
	{
		TrySetTextureByPath(data.IconPath, GetTexture(0));
		if (data.Level <= 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "SolarSchool_FactionNotJoined");
			return;
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"Lv.{data.Level}", true);
		}
	}
}
