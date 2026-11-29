using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.EnemyDetailBook;

public class KurotatoEnemyBasePropertyItem : GridProxyAbstract<KurotatoEnemyBasePropertyData>
{
	private class EBasePropertyComponent
	{
		public const int TexIcon = 0;

		public const int TextTitle = 1;

		public const int TextValue = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(KurotatoEnemyBasePropertyData data, bool isSelected, int gridIndex)
	{
		SetTextureByPath(data.IconPath, GetTexture(0));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
		GetText(2).SetText(data.Value.ToString(), true);
	}
}
