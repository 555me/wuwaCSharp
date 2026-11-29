using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class KurotatoAttrChangeItem : GridProxyAbstract<IKurotatoAttrChangeData>
{
	private static class EAttrItemComp
	{
		public const int TextAttr = 0;

		public const int TextureIcon = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture))
		};
	}

	public override void Refresh(IKurotatoAttrChangeData data, bool isSelected, int gridIndex)
	{
		GetText(0).SetText(data.Text, true);
		SetTextureByPath(data.IconPath, GetTexture(1));
	}
}
