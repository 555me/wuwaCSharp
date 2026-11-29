using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.LordGymPanel;

public class LordGymDifficultyStateItem : GridProxyAbstract<ELordGymDifficultyState>
{
	public static class EComponent
	{
		public const int TexState = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ELordGymDifficultyState state, bool isSelected, int gridIndex)
	{
		string resourceId = "";
		switch (state)
		{
		case ELordGymDifficultyState.Lock:
			resourceId = "T_MapDifficultyLock";
			break;
		case ELordGymDifficultyState.Empty:
			resourceId = "T_MapDifficultyEmpty";
			break;
		case ELordGymDifficultyState.Ticked:
			resourceId = "T_MapDifficultyTick";
			break;
		}
		string path = UiResourceConfig.Instance?.GetResourcePath(resourceId);
		SetTextureByPath(path, GetTexture(0));
	}
}
