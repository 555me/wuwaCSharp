using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeCollectTitleItem : SyncGridProxyAbstract<IRoverlikeCollectTitleData>
{
	private enum EComponents
	{
		TxtName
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

	public override void Refresh(IRoverlikeCollectTitleData data)
	{
		if (!StringUtils.IsEmpty(data.TitleKey))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TitleKey);
		}
	}
}
