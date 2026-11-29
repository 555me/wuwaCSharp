using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueSelectResultBaseView : UiViewBase
{
	public RogueSelectResultBaseView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(CloseBtn));
		num++;
		span2[num] = (1, new Action<EToggleState>(TabBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(RoguelikeModel.Instance.GetDescModel() == EDescModel.SIMPLE);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, true, false, false);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoguelikeDataUpdate, (Action)OnDescModelChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeDataUpdate, (Action)OnDescModelChange);
	}

	protected virtual void OnDescModelChange()
	{
		Refresh();
	}

	protected virtual void Refresh()
	{
	}

	protected virtual void OnCloseBtnClick()
	{
		CloseMe();
	}

	protected virtual void CloseBtn()
	{
		OnCloseBtnClick();
	}

	protected virtual void TabBtn(EToggleState state)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		RoguelikeModel.Instance.UpdateDescModel((int)state == 1);
	}
}
