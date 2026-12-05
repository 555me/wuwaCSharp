using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Letter.View;

public class LetterOptionItem : GridProxyAbstract<ITalkOption>
{
	private class EComponent
	{
		public const int TxtOption = 0;

		public const int TogOption = 1;
	}

	private ITalkOption? CurData;

	private Action<ITalkOption>? OnClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(ITalkOption data, bool isSelected, int gridIndex)
	{
		CurData = data;
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, true, false);
		}
		UUIText text = GetText(0);
		if (text != null && !string.IsNullOrEmpty(data.TidTalkOption))
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.TidTalkOption);
		}
	}

	public void SetOnClick(Action<ITalkOption> callback)
	{
		OnClickCallback = callback;
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && CurData != null)
		{
			OnClickCallback?.Invoke(CurData);
		}
	}
}
