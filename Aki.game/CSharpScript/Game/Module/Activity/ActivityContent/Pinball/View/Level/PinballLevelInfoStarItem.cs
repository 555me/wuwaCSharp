using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Level;

public class PinballLevelInfoStarItem : GridProxyAbstract<IPinballLevelStarData>
{
	private enum EComponent
	{
		SprLight,
		TxtConditionDesc
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IPinballLevelStarData data, bool isSelected, int gridIndex)
	{
		string textStringId = data.ConfigConditionDesc ?? "";
		int valueOrDefault = data.ConfigTargetValue.GetValueOrDefault();
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(valueOrDefault));
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.Passed);
		}
	}
}
