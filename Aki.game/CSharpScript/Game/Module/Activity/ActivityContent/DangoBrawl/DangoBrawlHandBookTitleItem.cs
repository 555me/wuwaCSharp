using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookTitleItem : SyncGridProxyAbstract<DangBrawlHandBookTitleData>
{
	private enum ETitleComponent
	{
		TexIcon,
		TxtName
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(DangBrawlHandBookTitleData data)
	{
		SetTextureByPath(data.Icon, GetTexture(0));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Title);
	}
}
