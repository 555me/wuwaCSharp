using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class InformationPopView : UiViewBase
{
	private class EComponentType
	{
		public const int TitleText = 0;

		public const int ContentScrollView = 1;

		public const int ContentText = 2;

		public const int ConfirmButton = 3;
	}

	public InformationPopView(UiViewInfo viewInfo)
		: base(viewInfo)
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
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickConfirmButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam is InformationPop val)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), val.Title);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), val.ContentText);
		}
	}

	private void OnClickConfirmButton()
	{
		CloseMe();
	}
}
