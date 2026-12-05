using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreeChargerPieceItemView : MatchThreePieceItemView
{
	private enum EComponent
	{
		Layout,
		LayoutItem
	}

	private SimpleGenericLayout? LivesLayout;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILayoutBase));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void RefreshAppearance()
	{
		if (Piece != null)
		{
			RefreshLives(GetLives(Piece));
		}
	}

	public override void RefreshLives(int lives)
	{
		UUILayoutBase layoutBase = GetLayoutBase(0);
		if (layoutBase != null)
		{
			if (LivesLayout == null)
			{
				LivesLayout = new SimpleGenericLayout(layoutBase);
			}
			LivesLayout.RebuildLayout(lives);
		}
	}

	private static int GetLives(Piece piece)
	{
		foreach (IPieceComponent component in piece.Components)
		{
			if (component is HealthComponent comp)
			{
				return piece.StateOf(comp).Val1;
			}
		}
		return 0;
	}
}
