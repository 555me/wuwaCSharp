using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MonsterDefenseItemOneIcon : MonsterDefenseItemIconBase
{
	private enum EChildType
	{
		TextIcon,
		AniIconIn,
		AniIconOut
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitIconAnim(1, 2);
	}

	protected override void OnRefresh()
	{
		UUIText text = GetText(0);
		if (text != null)
		{
			List<string> list = AttrData?.PathList;
			if (list == null || PathIndex < 0 || PathIndex >= list.Count)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("attrDataId", AttrData?.Id);
				buffer[1] = ("pathIndex", PathIndex);
				buffer[2] = ("pathCount", list?.Count ?? 0);
				instance.Error((ELogModule)35, (ELogAuthor)17, "怪物显性属性Icon路径索引越界", (ReadOnlySpan<(string, object)>)buffer);
				text.SetText("", true);
			}
			else
			{
				text.SetText(list[PathIndex], true);
			}
		}
	}
}
