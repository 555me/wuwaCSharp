using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlOccupationTagItem : GridProxyAbstract<int>
{
	private enum EItemComponent
	{
		TexTag,
		TxtTag,
		SprBg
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
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int tagId, bool isSelected, int gridIndex)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Nullable tagConfigById = DangoBrawlConfig.Instance.GetTagConfigById(tagId);
		DangoBrawlOccupationTag value = tagConfigById.Value;
		SetTextureByPath(value.Icon, GetTexture(0));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		value = tagConfigById.Value;
		instance.SetLocalTextNew(text, value.Name);
	}
}
