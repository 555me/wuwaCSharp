using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrMaterialsDeliveryLockItem : InfrMaterialsDeliveryLockItemBase
{
	private class EChildType
	{
		public const int LockSprite = 0;

		public const int LockDescriptionText = 1;

		public const int FunctionButton = 2;
	}

	private Action OnClickFunctionCb;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickFunction));
		BtnBindInfo = list2;
	}

	public void SetOnClickFunction(Action cb)
	{
		OnClickFunctionCb = cb;
	}

	private void OnClickFunction()
	{
		OnClickFunctionCb?.Invoke();
	}
}
