using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class RewardItem : GridProxyAbstract<ChangeItemInfoData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(ChangeItemInfoData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TitleId);
		GetText(2).SetText(data.Value, true);
	}
}
