using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class CommonKeyItem : KeyItemBase
{
	private enum EChildType
	{
		KeyTexture
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override UUIText? GetKeyText()
	{
		return null;
	}

	protected override UUITexture? GetKeyTexture()
	{
		return GetTexture(0);
	}

	protected override void OnSetGray()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUITexture keyTexture = GetKeyTexture();
		bool isGray = IsGray;
		Nullable val = ((UUIItem)keyTexture).changeColor;
		((UUIItem)keyTexture).SetChangeColor(isGray, ref val);
	}
}
