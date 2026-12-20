using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactLevelTitleItem : SyncGridProxyAbstract<ChronicleFunFactLevelTitleItemData>
{
	private enum ETitleComponent
	{
		TogTitleItem,
		TxtName,
		SprIcon,
		TxtProgress
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ChronicleFunFactLevelTitleItemData data)
	{
		SetSpriteByPath(data.Icon, GetSprite(2), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Title);
		UUIText text = GetText(3);
		((UUIItem)text).SetUIActive(data.ShowProgress);
		if (data.ShowProgress)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "WanderingTrails_Common_6", new _003C_003Ez__ReadOnlyArray<object>(new object[4] { "#ffffff", data.CurProgress, "#a6a6a6", data.MaxProgress }));
		}
	}
}
