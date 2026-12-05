using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRoleSelectInfoItem : GridProxyAbstract<RoverlikeRoleSelectInfoItemData>
{
	private class EComponents
	{
		public const int TxtInfoTitle = 0;

		public const int TxtInfoDescription = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(RoverlikeRoleSelectInfoItemData data, bool isSelected, int gridIndex)
	{
		UUIText text = GetText(0);
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.TitleTextId);
		}
		UUIText text2 = GetText(1);
		if (text2 != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text2, data.DescTextId);
		}
	}

	public override object GetKey(RoverlikeRoleSelectInfoItemData data, int gridIndex)
	{
		return gridIndex;
	}
}
