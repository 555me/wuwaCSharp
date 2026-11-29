using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay.Input;

public class DartsMobileInputPanel : UiPanelBase
{
	private enum EComponent
	{
		Root,
		Throw,
		Joystick
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnThrow));
		BtnBindInfo = list2;
	}

	public void SetVisible(bool visible)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
		if (!visible)
		{
			DartsController.Instance.FeedMobileAim(0f, 0f);
		}
	}

	public void FeedAxis(float x, float y)
	{
		DartsController.Instance.FeedMobileAim(x, y);
	}

	public void ReleaseAxis()
	{
		DartsController.Instance.FeedMobileAim(0f, 0f);
	}

	private void OnThrow()
	{
		DartsController.Instance.RequestMobileThrow();
	}
}
