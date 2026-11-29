using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeBuffAddItem : GridProxyAbstract<FlagChallengeBuffAddItemData>
{
	public FlagChallengeBuffAddItemData ItemData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(FlagChallengeBuffAddItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		UUITexture texture = GetTexture(0);
		SetTextureByPath(data.IconPath, texture);
		GetText(1).ShowTextNew(data.NameKey);
		GetText(2).SetText(data.Value, true);
	}
}
