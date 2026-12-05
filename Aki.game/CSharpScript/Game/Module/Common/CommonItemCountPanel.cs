using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common;

public class CommonItemCountPanel : UiPanelBase
{
	private class ECommonItemCountPanelDefine
	{
		public const int CountText = 0;

		public const int Close = 1;

		public const int Del = 2;

		public const int Yes = 3;

		public const int YesGroup = 4;

		public const int ZeroButton = 5;

		public const int OneButton = 6;

		public const int TwoButton = 7;

		public const int ThreeButton = 8;

		public const int FourButton = 9;

		public const int FiveButton = 10;

		public const int SixButton = 11;

		public const int SevenButton = 12;

		public const int EightButton = 13;

		public const int NineButton = 14;

		public const int TitleText = 15;
	}

	private const int MAX_DIGIT = 4;

	private const string MAX_NUMBER = "9999";

	private const int KEYCOUNT = 9;

	private string CountString = "";

	private UUIButtonComponent[]? NumButtons;

	private Action<int>? ConfirmFunction;

	private LevelSequencePlayer? LevelSequencePlayer;

	private string Count
	{
		get
		{
			return CountString;
		}
		set
		{
			CountString = value;
			GetText(0).SetText(CountString, true);
			GetInteractionGroup(4).SetInteractable(CountString.Length > 0);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIInteractionGroup));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClose));
		num++;
		span2[num] = (3, new Action(OnConfirm));
		num++;
		span2[num] = (2, new Action(OnDel));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		NumButtons = new UUIButtonComponent[10];
		for (int i = 0; i <= 9; i++)
		{
			UUIButtonComponent button = GetButton(5 + i);
			NumButtons[i] = button;
		}
		int j;
		for (j = 0; j <= 9; j++)
		{
			NumButtons[j].OnClickCallBack.Bind((Action)(() =>
			{
				if (Count.Length < 4)
				{
					Count += j;
				}
				else
				{
					Count = "9999";
				}
			}));
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(SequenceEvent);
	}

	private void SequenceEvent(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			SetActive(visibility: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
		UUIButtonComponent[] numButtons = NumButtons;
		for (int i = 0; i < numButtons.Length; i++)
		{
			((FScriptDelegate)numButtons[i].OnClickCallBack).Unbind();
		}
	}

	public void UpdateView(int itemCount)
	{
		Count = itemCount.ToString();
		RootItem.SetUIActive(true);
		RootItem.SetAsLastHierarchy();
	}

	private void OnClose()
	{
		PlayCloseSequence();
	}

	private void OnConfirm()
	{
		ConfirmFunction?.Invoke(int.Parse(Count));
		PlayCloseSequence();
	}

	private void OnDel()
	{
		Count = Count.Substring(0, Count.Length - 1);
	}

	public void SetTitleText(string text)
	{
		GetText(15).SetText(text, true);
	}

	public void PlayStartSequence(int itemCount)
	{
		SetActive(visibility: true);
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
		UpdateView(itemCount);
	}

	public void PlayCloseSequence()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Close");
	}

	public void SetConfirmFunction(Action<int> callback)
	{
		ConfirmFunction = callback;
	}
}
