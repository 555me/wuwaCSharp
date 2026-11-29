using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class PopupCaptionStateItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnFunctionA = 0;

		public const int SprIcon = 1;

		public const int TxtBtnTips = 2;
	}

	private FColor OldColor;

	private FColor ChangeColor;

	protected Action? OnClickCallBack;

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
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		OldColor = ((UUIItem)GetSprite(1)).GetColor();
		ChangeColor = FColor.FromHex("FFCC7B");
	}

	private void OnClickBtn()
	{
		OnClickCallBack?.Invoke();
	}

	public void BindClick(Action callback)
	{
		OnClickCallBack = callback;
	}

	public void SetTipsLocalText(string localKey)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), localKey);
	}

	public void SetCaptionChangeColor(bool useChangeColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		FColor color = (useChangeColor ? ChangeColor : OldColor);
		((UUIItem)GetSprite(1)).SetColor(color);
		((UUIItem)GetText(2)).SetColor(color);
	}
}
