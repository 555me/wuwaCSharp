using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class PhantomConfigEditToggle : UiPanelBase
{
	private enum EToggle
	{
		Toggle,
		Txt
	}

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
		span2[num] = (0, new Action<EToggleState>(OnClickedToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(((ServerStorageModel.Instance.Get((EClientStorageSystemIdType)26) as ServerStorageBoolean)?.Get() == true) ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, true);
		}
	}

	private void OnClickedToggle(EToggleState state)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageBoolean obj = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)26) as ServerStorageBoolean;
		bool valueOrDefault = obj?.Get() == true;
		obj?.Set(!valueOrDefault);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(!valueOrDefault), false, false, false);
		}
	}
}
