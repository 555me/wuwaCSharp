using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MonsterDefenseItemTwoIcon : MonsterDefenseItemIconBase
{
	private enum EChildType
	{
		SprIconBg,
		TexIcon,
		AniIconIn,
		AniIconOut
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitIconAnim(2, 3);
	}

	protected override void OnRefresh()
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(0);
		UUITexture texture = GetTexture(1);
		List<string> list = AttrData?.PathList;
		int num = PathIndex * 2;
		int num2 = num + 1;
		if (list == null || num < 0 || num2 >= list.Count)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("attrDataId", AttrData?.Id);
			buffer[1] = ("pathIndex", PathIndex);
			buffer[2] = ("pathCount", list?.Count ?? 0);
			instance.Error((ELogModule)35, (ELogAuthor)17, "怪物显性属性Icon路径索引越界", (ReadOnlySpan<(string, object)>)buffer);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
		else
		{
			if (sprite != null)
			{
				FColor color = FColor.FromHex(list[num]);
				((UUIItem)sprite).SetColor(color);
			}
			if (texture != null)
			{
				TrySetTextureByPath(list[num2], texture);
			}
		}
	}
}
