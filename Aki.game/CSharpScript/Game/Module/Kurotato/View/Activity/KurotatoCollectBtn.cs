using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class KurotatoCollectBtn : UiPanelBase
{
	private enum ECollectBtnComponents
	{
		BtnSelf,
		TextNum,
		RedDot
	}

	public Action? ClickCallback;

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
		span2[num] = (0, new Action(OnSelfBtnClick));
		BtnBindInfo = list2;
	}

	public void RefreshView()
	{
		KurotatoActivityData activityData = KurotatoActivityController.Instance.GetActivityData();
		(int, int) roleUnlockNum = activityData.GetRoleUnlockNum();
		int item = roleUnlockNum.Item1;
		int item2 = roleUnlockNum.Item2;
		(int, int) itemUnlockNum = activityData.GetItemUnlockNum();
		int item3 = itemUnlockNum.Item1;
		int item4 = itemUnlockNum.Item2;
		(int, int) weaponUnlockNum = activityData.GetWeaponUnlockNum();
		int item5 = weaponUnlockNum.Item1;
		int item6 = weaponUnlockNum.Item2;
		int num = item + item3 + item5;
		int num2 = item2 + item4 + item6;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(num + "/" + num2, true);
		}
		bool uIActive = activityData.IsRoleHasRedDot() || activityData.IsKurotatoItemHasRedDot() || activityData.IsKurotatoWeaponHasRedDot();
		GetItem(2).SetUIActive(uIActive);
	}

	private void OnSelfBtnClick()
	{
		ClickCallback?.Invoke();
	}
}
