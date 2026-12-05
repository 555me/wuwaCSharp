using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Forging.View;

public class AttributeItemInternal : AttributeItem
{
	public class EAttributeItemInternalDefine
	{
		public const int Name = 0;

		public const int CurrentValue = 1;

		public const int NextItem = 2;

		public const int NextValue = 3;

		public const int Icon = 4;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void SetBgActive()
	{
	}
}
