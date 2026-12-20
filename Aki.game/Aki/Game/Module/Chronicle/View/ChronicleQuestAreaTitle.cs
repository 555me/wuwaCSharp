using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleQuestAreaTitle : SyncGridProxyAbstract<ChronicleQuestAreaData>
{
	private enum EChildType
	{
		Toggle,
		Name,
		Progress
	}

	private ChronicleQuestAreaData? Data;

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
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetText(2).SetRichText(true);
	}

	public override void Refresh(ChronicleQuestAreaData data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable config = ConfigStateByStateId.GetConfig(data.AreaId, true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			State valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.StateName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		instance.SetLocalTextNew(text, (string?)obj);
		GetText(2).SetText($"<color=#ffffff>{data.FinishedCount}/</color><color=#a6a6a6>{data.TotalCount}</color>", true);
		GetExtendToggle(0).SetToggleState((EToggleState)(data.Expanded ? 1 : 0), false, false, false);
	}

	public override void Clear()
	{
		Data = null;
	}

	private void OnToggle(EToggleState state)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		Data?.OnExpandedChanged(Data.AreaId, (int)state == 1);
	}
}
