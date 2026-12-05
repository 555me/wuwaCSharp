using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BabelTowerQuestTabItem : GridProxyAbstract<int>
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int TitleText = 1;

		public const int RedDotItem = 2;
	}

	private int TabIndex;

	public Action<UUIExtendToggle, int>? OnClickToggleCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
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
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.BabelTowerRefreshQuestState, (Action)BabelTowerRefreshQuestState);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.BabelTowerRefreshQuestState, (Action)BabelTowerRefreshQuestState);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		TabIndex = data;
		int num = 4 + data;
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		GetItem(2).SetUIActive(babelTowerData.GetQuestTabRedDot(TabIndex));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "BabelTowerTaskType_" + num);
	}

	private void OnClickToggle(EToggleState state)
	{
		OnClickToggleCallBack?.Invoke(GetExtendToggle(0), TabIndex);
	}

	public void SelectToggle()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		OnClickToggleCallBack?.Invoke(GetExtendToggle(0), TabIndex);
	}

	private void BabelTowerRefreshQuestState()
	{
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		GetItem(2).SetUIActive(babelTowerData.GetQuestTabRedDot(TabIndex));
	}
}
