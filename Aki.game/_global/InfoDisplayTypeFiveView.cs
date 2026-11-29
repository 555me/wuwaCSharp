using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class InfoDisplayTypeFiveView : UiViewBase
{
	private class EComponentType
	{
		public const int TitleText = 0;

		public const int DescText = 1;

		public const int CloseButton = 2;
	}

	public InfoDisplayTypeFiveView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickCloseBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigInfoDisplayById.GetConfig(InfoDisplayModel.Instance.CurrentInformationId(), true);
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			InfoDisplay value = config.Value;
			instance.SetLocalTextNew(text, value.Title);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(1);
			value = config.Value;
			instance2.SetLocalTextNew(text2, value.Text);
		}
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
