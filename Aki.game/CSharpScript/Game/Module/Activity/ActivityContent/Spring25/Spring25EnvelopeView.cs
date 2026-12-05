using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Spring25;

public class Spring25EnvelopeView : UiViewBase
{
	private class EComponent
	{
		public const int InfoText = 0;

		public const int BackButton = 1;

		public const int ConfirmButton = 2;

		public const int TitleText = 3;
	}

	public Spring25EnvelopeView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(HandleBackClick));
		num++;
		span2[num] = (2, new Action(HandleConfirmClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Spring25EnvelopeViewData spring25EnvelopeViewData = OpenParam as Spring25EnvelopeViewData;
		LguiUtil.Instance.TrySetLocalTextNew(GetText(0), spring25EnvelopeViewData.InfoTextId);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(3), spring25EnvelopeViewData.TitleTextId);
	}

	private void HandleBackClick()
	{
		ActivitySpring25Controller.Instance.HandleResetCurrentSignId();
		CloseMe();
	}

	private void HandleConfirmClick()
	{
		ActivitySpring25Controller.Instance.HandleResetCurrentSignId();
		CloseMe();
	}
}
