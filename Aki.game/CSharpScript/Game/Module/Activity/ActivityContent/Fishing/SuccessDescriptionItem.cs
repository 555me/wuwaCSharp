using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class SuccessDescriptionItem : GridProxyAbstract<SingleText>
{
	private class EDescriptionNode
	{
		public const int TextDescription = 0;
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

	public void SetDescriptionText(SingleText text)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), text.TextId, text.Params);
	}

	public override void Refresh(SingleText data, bool isSelected, int gridIndex)
	{
		SetDescriptionText(data);
	}
}
