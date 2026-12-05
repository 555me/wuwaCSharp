using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBtnItem : UiPanelBase
{
	private class EComponents
	{
		public const int Btn = 0;

		public const int Text = 1;

		public const int RedDot = 2;
	}

	private Action? ClickCallback;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnClick));
		BtnBindInfo = list2;
	}

	public void SetClickCallback(Action callback)
	{
		ClickCallback = callback;
	}

	public void SetEnable(bool enable)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(enable);
		}
	}

	public void SetTextByTextId(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId);
	}

	public void SetRedDotVisible(bool bVisible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	public void PlaySequenceByName(string sequenceName)
	{
		if (SequencePlayer == null)
		{
			SequencePlayer = new LevelSequencePlayer(RootItem);
		}
		SequencePlayer.PlayLevelSequenceByName(sequenceName);
	}

	private void OnBtnClick()
	{
		ClickCallback?.Invoke();
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		ClickCallback = null;
	}
}
