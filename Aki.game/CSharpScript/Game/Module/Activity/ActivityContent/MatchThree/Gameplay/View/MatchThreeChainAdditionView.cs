using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreeChainAdditionView : MatchThreePieceAdditionView
{
	private enum EComponent
	{
		TxtCounter
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return PlayAnimAsync("Start");
	}

	protected override void RefreshAppearance()
	{
		UUIText text = GetText(0);
		if (Piece == null || Component == null)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		int val = Piece.StateOf(Component).Val1;
		bool uIActive = val > 0;
		if (text != null)
		{
			text.SetText(val.ToString(), true);
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(uIActive);
		}
	}
}
