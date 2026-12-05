using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeRandomEventItem : GridProxyAbstract<RogueGainEntry>
{
	private class ERoguelikeRandomEventItemDefine
	{
		public const int BtnEvent = 0;

		public const int TxtTitle = 1;

		public const int TxtDesc = 2;
	}

	public RogueGainEntry Data;

	public Action<RoguelikeRandomEventItem, EToggleState>? OnSelectHandle;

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
	}

	protected override void OnStart()
	{
		((FMulticastScriptDelegate)GetExtendToggle(0).OnStateChange).Clear();
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnClickEvent);
	}

	protected void OnClickEvent(EToggleState toggleState)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeModel.Instance.CurrentRogueGainEntry = (((int)toggleState == 1) ? Data : null);
		if (OnSelectHandle != null)
		{
			OnSelectHandle(this, toggleState);
		}
	}

	public void SetButtonState(bool isSelected)
	{
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(isSelected);
	}

	public void SetToggleState(bool isSelected)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
	}

	public EToggleState GetToggleState()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetExtendToggle(0).GetToggleState();
	}

	public override void Refresh(RogueGainEntry entry, bool isSelected, int gridIndex)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		Data = entry;
		Nullable rogueEventConfigById = RoguelikeConfig.Instance.GetRogueEventConfigById(entry.ConfigId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		object obj;
		RogueEvent valueOrDefault;
		if (!rogueEventConfigById.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = rogueEventConfigById.GetValueOrDefault();
			obj = valueOrDefault.Title;
		}
		if (obj == null)
		{
			obj = "";
		}
		instance.SetLocalTextNew(text, (string?)obj);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(2);
		object obj2;
		if (!rogueEventConfigById.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = rogueEventConfigById.GetValueOrDefault();
			obj2 = valueOrDefault.TextId;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		instance2.SetLocalTextNew(text2, (string?)obj2);
		bool flag = entry.IsSell ?? (RoguelikeModel.Instance.GetRoguelikeCurrency(80100000) >= entry.Cost);
		SetButtonState(!entry.IsSelect & flag);
	}
}
