using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisRotationButton : UiPanelBase
{
	private static class EComponents
	{
		public const int BtnRotation = 0;

		public const int SprArrow = 1;

		public const int TxtTips = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "Tetris2UIText_006");
		SetEnabled(enabled: false);
	}

	protected override void OnBeforeDestroy()
	{
		SetEnabled(enabled: false);
	}

	public void SetEnabled(bool enabled)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(enabled);
		}
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			bool flag = enabled;
			Nullable val = null;
			((UUIItem)sprite).SetChangeColor(flag, ref val);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			bool flag2 = enabled;
			Nullable val = null;
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
	}
}
