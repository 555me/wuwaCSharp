using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

internal sealed class ChronicleQuestPopConditionItem : GridProxyAbstract<ChronicleUnlockConditionData>
{
	private enum EChildType
	{
		Button,
		Text,
		Finished,
		Tips,
		Goto
	}

	private ChronicleUnlockConditionData? Data;

	public Action<ChronicleUnlockConditionData>? OnClick;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickCondition));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetText(1).OnSelfLanguageChange.Bind((Action)RefreshText);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetText(1).OnSelfLanguageChange).Unbind();
	}

	public override void Refresh(ChronicleUnlockConditionData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshText();
		RefreshState();
	}

	private void RefreshText()
	{
		if (Data != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), Data.TextKey, Data.TextParams);
		}
	}

	public void RefreshState()
	{
		if (Data != null)
		{
			EChronicleConditionState branchConditionState = ChronicleController.Instance.GetBranchConditionState(Data);
			GetItem(2).SetUIActive(branchConditionState == EChronicleConditionState.Finished);
			GetItem(3).SetUIActive(branchConditionState == EChronicleConditionState.Tips);
			GetItem(4).SetUIActive(branchConditionState == EChronicleConditionState.Goto);
			UUIButtonComponent button = GetButton(0);
			bool selfInteractive = (uint)(branchConditionState - 2) <= 1u;
			((UUISelectableComponent)button).SetSelfInteractive(selfInteractive);
		}
	}

	public override object GetKey(ChronicleUnlockConditionData data, int displayIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Condition conditionConfig = data.ConditionConfig;
		return conditionConfig.Id;
	}

	private void OnClickCondition()
	{
		if (Data != null)
		{
			OnClick?.Invoke(Data);
		}
	}
}
