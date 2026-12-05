using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisRewardTipPanel : UiPanelBase
{
	private static class EComponents
	{
		public const int SprFinish = 0;

		public const int TxtTitle = 1;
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

	public void SetTargetText(int target)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Tetris2UIText_003", new _003C_003Ez__ReadOnlySingleElementList<object>(target));
	}

	public void SetTargetCompleted(bool isCompleted)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isCompleted);
		}
	}
}
