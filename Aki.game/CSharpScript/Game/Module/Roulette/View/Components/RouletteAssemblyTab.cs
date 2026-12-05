using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roulette.View.Components;

public class RouletteAssemblyTab : GridProxyAbstract<int>
{
	private int TypeId;

	public Action<int, bool>? ToggleCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		ToggleCallBack?.Invoke(TypeId, (int)toggleState == 1);
	}

	public override void Refresh(int typeId, bool isSelected, int gridIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		TypeId = typeId;
		ExploreRouletteType value = RouletteConfig.Instance.GetExploreRouletteTypeById(typeId).Value;
		SetTextureShowUntilLoaded(value.TabIcon, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.TabName);
		SetToggleState(isSelected, bFireEvent: false);
	}

	public void SetToggleState(bool isSelected, bool bFireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, bFireEvent, false, false);
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}
}
