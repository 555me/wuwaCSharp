using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class FlagChallengePauseInfoItem : GridProxyAbstract<FlagChallengePauseInfo>
{
	private enum EInfoItemType
	{
		IconSprite,
		TitleTxt,
		ContentTxt,
		SplitSprite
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
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(FlagChallengePauseInfo data, bool isSelected, int gridIndex)
	{
		SetSpriteByPath(data.IconPath, GetSprite(0), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TitleKey);
		GetText(2).SetText(data.Content, true);
		((UUIItem)GetSprite(3)).SetUIActive(data.ShowLine);
	}
}
