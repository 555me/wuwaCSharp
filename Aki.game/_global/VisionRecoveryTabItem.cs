using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class VisionRecoveryTabItem : GridProxyAbstract<EVisionRecoveryTabViewType>
{
	private enum EComponent
	{
		Toggle,
		NameText
	}

	private EVisionRecoveryTabViewType Type;

	public Action<EVisionRecoveryTabViewType, UUIExtendToggle>? OnClickToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(EVisionRecoveryTabViewType data, bool isSelected, int gridIndex)
	{
		Type = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), CalabashDefine.visionRecoveryTabViewTypeName[Type]);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickToggleCallBack?.Invoke(Type, GetExtendToggle(0));
	}

	public void SelectToggle()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, true, false, false);
	}
}
