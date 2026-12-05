using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeCollectEmptyItem : SyncGridProxyAbstract<IRoverlikeCollectEmptyData>
{
	private class EComponents
	{
		public const int PanelSelf = 0;

		public const int TxtInfo = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IRoverlikeCollectEmptyData data)
	{
		UUIText text = GetText(1);
		if (text != null && !StringUtils.IsEmpty(data.Txt))
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.Txt);
		}
	}
}
