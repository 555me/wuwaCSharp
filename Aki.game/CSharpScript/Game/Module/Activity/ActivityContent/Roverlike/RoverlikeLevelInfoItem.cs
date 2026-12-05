using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLevelInfoItem : GridProxyAbstract<RoverlikeLevelInfoItemData>
{
	private class EComponents
	{
		public const int TxtInfo = 0;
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

	public override void Refresh(RoverlikeLevelInfoItemData data, bool isSelected, int gridIndex)
	{
		UUIText text = GetText(0);
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.TextId, data.Params);
		}
	}

	public void PlayRefreshAnim()
	{
	}

	public override object GetKey(RoverlikeLevelInfoItemData data, int gridIndex)
	{
		return gridIndex;
	}
}
