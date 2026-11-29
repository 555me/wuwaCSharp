using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class FlagChallengeResultLevelPanel : UiPanelBase
{
	private enum EChildComponentType
	{
		LevelArtText,
		BoxLevelText,
		LevelDiffText,
		ArrowSprite
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void SetLevelText(string level, string levelDiff, string boxLevel)
	{
		GetArtText(0).SetText(level);
		GetText(2).SetText(levelDiff, true);
		GetText(1).SetText(boxLevel, true);
	}
}
