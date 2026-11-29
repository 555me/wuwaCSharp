using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameSpeedItem : UiPanelBase
{
	private enum EComponents
	{
		ChangeButton,
		SpeedText,
		SpeedArrow,
		FastSpeedArrow
	}

	internal Action? Clicked;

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
		span[num2] = (2, typeof(UUISprite));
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
		Refresh(DiceGameMatchModel.Instance.PlaybackSpeed, interactive: false);
	}

	internal void Refresh(float speed, bool interactive)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "PrefabTextItem_2528272769_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(speed.ToString("F1", CultureInfo.InvariantCulture)));
		((UUIItem)GetSprite(2)).SetUIActive(speed == 1f || speed == 1.5f);
		((UUIItem)GetSprite(3)).SetUIActive(speed == 2f);
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(interactive);
	}

	private void OnClick()
	{
		Clicked?.Invoke();
	}

	protected override void OnBeforeDestroy()
	{
		Clicked = null;
	}
}
