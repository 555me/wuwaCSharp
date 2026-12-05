using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleTechTreeSwitchItem : GridProxyAbstract<int>
{
	private class EMotorTechTreeSwitchItemComponent
	{
		public const int TogItem = 0;

		public const int TexIcon = 1;

		public const int CurSelectItem = 2;

		public const int TxtName = 3;

		public const int TxtName2 = 4;
	}

	public Action<int, UUIExtendToggle>? OnClickToggleBack;

	private int TechTreeType;

	private int CurTechTreeType;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickItem)) };
	}

	protected override void OnStart()
	{
		CurTechTreeType = MotorcycleDevelopModel.Instance.GetCurTreeType();
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorTechTreeConfig = MotorConfig.Instance.GetMotorTechTreeConfig(data);
		if (motorTechTreeConfig.HasValue)
		{
			TechTreeType = data;
			MotorTechTree value = motorTechTreeConfig.Value;
			SetTextureByPath(value.Icon512, GetTexture(1));
			GetItem(2).SetUIActive(data == CurTechTreeType);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			value = motorTechTreeConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		if (TechTreeType > 0)
		{
			OnClickToggleBack?.Invoke(TechTreeType, GetExtendToggle(0));
		}
	}

	private void OnClickItem(EToggleState toggleState)
	{
		if (TechTreeType > 0)
		{
			OnClickToggleBack?.Invoke(TechTreeType, GetExtendToggle(0));
		}
	}
}
