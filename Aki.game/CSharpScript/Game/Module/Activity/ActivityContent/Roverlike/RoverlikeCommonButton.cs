using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeCommonButton : UiPanelBase
{
	private class ERoverlikeCommonButton
	{
		public const int BtnCommon = 0;

		public const int TxtName = 1;

		public const int RedDot = 2;

		public const int SprColor = 3;
	}

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyList<FColor> CommonButtonColors = new List<FColor>
	{
		FColor.FromHex("#469ffb"),
		FColor.FromHex("#7960ff"),
		FColor.FromHex("#f22647")
	};

	private Action? ClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void SetClickCallback(Action callback)
	{
		ClickCallback = callback;
	}

	public void RefreshByDifficulty(int difficulty)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int index = Math.Min(Math.Max(((difficulty == 0) ? 1 : difficulty) - 1, 0), 2);
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(CommonButtonColors[index]);
		}
	}

	private void OnClick()
	{
		ClickCallback?.Invoke();
	}

	static RoverlikeCommonButton()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
	}
}
