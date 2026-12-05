using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollDescriptionItem : SyncGridProxyAbstract<IDollDescriptionItemData>
{
	private DollDescriptionIconItemPanel? DollIconItem;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		DollIconItem = new DollDescriptionIconItemPanel();
		DollIconItem.CreateThenShowByActor(((UActorComponent)GetItem(0)).GetOwner());
	}

	public override void Refresh(IDollDescriptionItemData data)
	{
		DollIconItem?.SetIconTexture(data.IconPath);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TextTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.TextContent);
	}
}
