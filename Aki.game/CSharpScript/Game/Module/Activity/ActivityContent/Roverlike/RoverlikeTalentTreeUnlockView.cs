using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeTalentTreeUnlockView : UiViewBase
{
	private class EComponentDefine
	{
		public const int BtnClose = 0;

		public const int TxtInfo = 1;

		public const int TxtTips = 2;
	}

	public RoverlikeTalentTreeUnlockView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickClose));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (OpenParam is RoverlikeTalentUnlockViewParam roverlikeTalentUnlockViewParam && !string.IsNullOrEmpty(roverlikeTalentUnlockViewParam.DescTextId))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), roverlikeTalentUnlockViewParam.DescTextId, roverlikeTalentUnlockViewParam.DescParams.ToArray());
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
