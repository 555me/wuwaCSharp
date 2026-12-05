using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VersionPreheatButton : UiPanelBase
{
	private class EButtonComponent
	{
		public const int RootButton = 0;

		public const int ConfirmText = 1;

		public const int RedDotItem = 2;
	}

	public TVersionPreheatQuestDetailClickFunc ClickRewardFunc;

	public int? ClickRewardPassData;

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
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(HandleOnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_RoleQuestGoto_Text");
	}

	private void HandleOnClick()
	{
		if (ClickRewardFunc != null && ClickRewardPassData.HasValue)
		{
			ClickRewardFunc(ClickRewardPassData.Value);
		}
	}
}
