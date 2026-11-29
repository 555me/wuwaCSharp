using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;

public class KurotatoLevelTitleItem : SyncGridProxyAbstract<KurotatoLevelTitleItemData>
{
	private enum EComponents
	{
		TextName,
		TextureBg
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
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(KurotatoLevelTitleItemData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TextId);
		SetTextureByPath(data.BgPath, GetTexture(1));
	}
}
