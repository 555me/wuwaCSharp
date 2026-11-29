using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleLevelActiveTreeItem : UiPanelBase
{
	private class EMotorLevelActiveTreeItemComponent
	{
		public const int TexIcon = 0;

		public const int TxtName = 1;

		public const int BtnShowDetail = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnBtnShowDetailClick)) };
	}

	public void Refresh()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		int curTreeType = MotorcycleDevelopModel.Instance.GetCurTreeType();
		Nullable motorTechTreeConfig = MotorConfig.Instance.GetMotorTechTreeConfig(curTreeType);
		MotorTechTree value = motorTechTreeConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(0));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		value = motorTechTreeConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
	}

	private void OnBtnShowDetailClick()
	{
		int curTreeType = MotorcycleDevelopModel.Instance.GetCurTreeType();
		UiManager.Instance.OpenView(EUiViewName.MotorcycleTechTreeDetailView, curTreeType);
	}
}
