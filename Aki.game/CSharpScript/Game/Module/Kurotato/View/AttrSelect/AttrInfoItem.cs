using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.AttrSelect;

internal class AttrInfoItem : SyncGridProxyAbstract<IKurotatoAttrDisplay>
{
	private class EAttrItemComp
	{
		public const int TextInfo = 0;

		public const int TextureIcon = 1;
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

	public override void Refresh(IKurotatoAttrDisplay data)
	{
		GetText(0).SetText(data.Text, true);
		SetTextureByPath(data.Icon, GetTexture(1));
	}
}
