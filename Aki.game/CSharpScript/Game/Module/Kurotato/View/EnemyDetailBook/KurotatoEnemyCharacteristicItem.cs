using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.EnemyDetailBook;

public class KurotatoEnemyCharacteristicItem : GridProxyAbstract<KurotatoEnemyCharacteristicData>
{
	private class ECharacteristicComponent
	{
		public const int SpriteIcon = 0;

		public const int TextTitle = 1;

		public const int TextDesc = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(KurotatoEnemyCharacteristicData data, bool isSelected, int gridIndex)
	{
		SetSpriteByPath(data.IconPath, GetSprite(0), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.Desc);
	}
}
