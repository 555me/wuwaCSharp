using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleDiyPresetIconItem : GridProxyAbstract<string>
{
	private class EMotorDiyPresetIconComponent
	{
		public const int TexIcon = 0;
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

	public override void Refresh(string data, bool isSelected, int gridIndex)
	{
		SetTextureByPath(data, GetTexture(0));
	}
}
