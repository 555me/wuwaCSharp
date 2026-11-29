using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Monster;

public class PinballMonsterSkillTabItem : GridProxyAbstract<IPinballMonsterSkillTabItemData>
{
	private enum EComponents
	{
		ItemToggle,
		NameText
	}

	private IPinballMonsterSkillTabItemData? Data;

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
		span2[num] = (0, new Action<EToggleState>(OnItemToggleStateChange));
		BtnBindInfo = list2;
	}

	public override void Refresh(IPinballMonsterSkillTabItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshToggle(bJumpToEnd: true);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
	}

	public void RefreshToggle(bool bJumpToEnd)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			EToggleState val = (EToggleState)(Data.IsSelected ? 1 : 0);
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState(val, false, false, bJumpToEnd);
			}
		}
	}

	private void OnItemToggleStateChange(EToggleState state)
	{
		if (Data != null)
		{
			Data.OnSelected(GridIndex);
		}
	}
}
