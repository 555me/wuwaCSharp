using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuickChatText : UiPanelBase
{
	private class EChildType
	{
		public const int QuickChatText = 0;

		public const int QuickChatButton = 1;
	}

	private string QuickChatString = "";

	private Action<string>? OnClicked;

	public QuickChatText(AActor rootActor)
	{
		CreateThenShowByActor(rootActor);
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickedQuickChatButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		OnClicked = null;
	}

	private void OnClickedQuickChatButton()
	{
		OnClicked?.Invoke(QuickChatString);
	}

	public void Refresh(string quickChatString)
	{
		GetText(0).SetText(quickChatString, true);
		QuickChatString = quickChatString;
	}

	public void BindOnClicked(Action<string> onClicked)
	{
		OnClicked = onClicked;
	}
}
