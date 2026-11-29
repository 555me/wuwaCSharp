using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;

public class KurotatoLevelTargetItem : GridProxyAbstract<KurotatoLevelTargetItemData>
{
	private enum EComponent
	{
		TextDesc,
		ItemFinishIcon,
		ItemUnFinishIcon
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

	public override void Refresh(KurotatoLevelTargetItemData data, bool isSelected, int gridIndex)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, data.Text);
		if (text != null)
		{
			bool isFinish = data.IsFinish;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(isFinish, ref val);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!data.IsEndless && data.IsFinish);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!data.IsEndless && !data.IsFinish);
		}
	}
}
