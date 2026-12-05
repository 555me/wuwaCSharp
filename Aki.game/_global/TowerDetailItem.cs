using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TowerDetailItem : GridProxyAbstract<int>
{
	private enum EChildType
	{
		FloorToggle,
		FloorNumberText
	}

	private Action<int>? OnClickToggleHandle;

	private int TowerId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		TowerId = data;
		Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(data);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		TowerConfig value = towerInfo.Value;
		instance.SetLocalTextNew(text, "Text_TowerOnlyFloor_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(value.Floor));
		if (data == TowerModel.Instance.CurrentSelectFloor)
		{
			SetToggleState((EToggleState)1);
		}
		else
		{
			SetToggleState((EToggleState)0);
		}
	}

	public void BindOnClickToggle(Action<int> onClickToggle)
	{
		OnClickToggleHandle = onClickToggle;
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, false, false, false);
		if ((int)state == 1)
		{
			OnClickToggle(state);
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickToggleHandle?.Invoke(TowerId);
	}

	protected override void OnBeforeDestroy()
	{
		OnClickToggleHandle = null;
	}
}
