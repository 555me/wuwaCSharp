using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeEventChoiceItem : GridProxyAbstract<IRoverlikeEventChoiceData>
{
	private class EComponents
	{
		public const int TogCommon = 0;

		public const int TxtName = 1;
	}

	private IRoverlikeEventChoiceData? CurrentData;

	private Action<IRoverlikeEventChoiceData>? OnItemSelect;

	public void BindOnItemSelect(Action<IRoverlikeEventChoiceData> callback)
	{
		OnItemSelect = callback;
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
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
		span2[num] = (0, new Action<EToggleState>(OnTogCommonStateChanged));
		BtnBindInfo = list2;
	}

	public override void Refresh(IRoverlikeEventChoiceData data, bool isSelected, int gridIndex)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		if (RoverlikeConfig.Instance.GetEventChoiceConfig(data.ConfigId).HasValue)
		{
			RefreshDescMode();
			GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	public void RefreshDescMode()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentData != null)
		{
			Nullable eventChoiceConfig = RoverlikeConfig.Instance.GetEventChoiceConfig(CurrentData.ConfigId);
			if (eventChoiceConfig.HasValue)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(1);
				RoverRogueEventChoice value = eventChoiceConfig.Value;
				string desc = value.Desc;
				value = eventChoiceConfig.Value;
				instance.SetLocalTextNew(text, desc, value.Params());
			}
		}
	}

	private void OnTogCommonStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && CurrentData != null)
		{
			OnItemSelect?.Invoke(CurrentData);
		}
	}

	protected override void OnStart()
	{
		ITermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(1),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.Roverlike
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(1));
		OnItemSelect = null;
	}
}
