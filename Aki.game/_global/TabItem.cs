using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class TabItem : GridProxyAbstract<TabData>
{
	private class ETabComponent
	{
		public const int FrameItem = 0;

		public const int Text = 1;

		public const int Toggle = 2;

		public const int RedDot = 3;
	}

	private TabData? CurrentData;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (CurrentData.ClickCallBack != null)
		{
			CurrentData.ClickCallBack(CurrentData.TabId);
		}
	}

	public override void Refresh(TabData data, bool isSelected, int gridIndex)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		Nullable abyssRewardTabById = DangoAbyssConfig.Instance.GetAbyssRewardTabById(data.TabId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		AbyssRewardTab value = abyssRewardTabById.Value;
		instance.SetLocalTextNew(text, value.Name);
		EToggleState val = (EToggleState)((data.TabId == data.CurrentSelectTabId) ? 1 : 0);
		GetExtendToggle(2).SetToggleState(val, false, false, false);
		RefreshRedDot();
	}

	public void RefreshRedDot()
	{
		if (CurrentData == null)
		{
			return;
		}
		IActivityRewardData[] taskActivityRewardDataList = CurrentData.ActivityData.GetTaskActivityRewardDataList(2, CurrentData.TabId);
		bool uIActive = false;
		IActivityRewardData[] array = taskActivityRewardDataList;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].RewardState == EActivityRewardState.Enable)
			{
				uIActive = true;
				break;
			}
		}
		GetItem(3).SetUIActive(uIActive);
	}
}
