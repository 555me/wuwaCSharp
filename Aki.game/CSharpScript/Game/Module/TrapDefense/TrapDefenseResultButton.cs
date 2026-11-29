using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseResultButton : UiPanelBase
{
	private class EBtn
	{
		public const int Btn = 0;

		public const int RedDot = 1;
	}

	public Action? OnClickCb;

	private ERedDotName? RedDotName;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedBtn));
		BtnBindInfo = list2;
	}

	public void BindRedDot(ERedDotName redDotName, int? uid = null)
	{
		RedDotName = redDotName;
		UUIItem item = GetItem(1);
		RedDotController.Instance.BindRedDot(redDotName, item, null, uid.GetValueOrDefault());
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			UUIItem item = GetItem(1);
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, item);
		}
	}

	private void OnClickedBtn()
	{
		if (OnClickCb != null)
		{
			OnClickCb();
		}
	}
}
