using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class CyberPunkTaskTopItem : UiPanelBase
{
	private static class ETopItemComponent
	{
		public const int TitleSpriteIcon = 0;

		public const int TxtTitle = 1;

		public const int BtnHelpInfo = 2;

		public const int BtnBack = 3;
	}

	private Action? CloseCallback;

	private Action? HelpCallback;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickHelp));
		num++;
		span2[num] = (3, new Action(OnClickBack));
		BtnBindInfo = list2;
	}

	public void SetOnClose(Action callback)
	{
		CloseCallback = callback;
	}

	public void SetOnHelp(Action callback)
	{
		HelpCallback = callback;
	}

	public void SetTitleByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetTitleByText(string text)
	{
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetTitleIconByPath(string path)
	{
		SetSpriteByPath(path, GetSprite(0), setSize: false);
	}

	private void OnClickHelp()
	{
		HelpCallback?.Invoke();
	}

	private void OnClickBack()
	{
		CloseCallback?.Invoke();
	}
}
