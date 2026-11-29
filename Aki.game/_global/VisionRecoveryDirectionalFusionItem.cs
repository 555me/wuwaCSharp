using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionRecoveryDirectionalFusionItem : UiPanelBase
{
	private enum EComponent
	{
		Button,
		BgSprite,
		IconTexture,
		NameText
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickButton)) };
	}

	public void RefreshItem()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(2);
		UUIText text = GetText(3);
		int directionalFusionTargetFetterGroup = CalabashModel.Instance.DirectionalFusionTargetFetterGroup;
		if (directionalFusionTargetFetterGroup == 0)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_IconElementAttriNone");
			SetTextureByPath(resourcePath, texture);
			((UUIItem)text).SetUIActive(false);
			return;
		}
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(directionalFusionTargetFetterGroup);
		string aimModelElementPath = fetterGroupById.AimModelElementPath;
		if (!string.IsNullOrEmpty(aimModelElementPath))
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text, fetterGroupById.FetterGroupName);
			SetTextureByPath(aimModelElementPath, texture);
		}
	}

	private void OnClickButton()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.VisionDirectionalFusionSelectTargetView))
		{
			UiManager.Instance.OpenView(EUiViewName.VisionDirectionalFusionSelectTargetView);
		}
	}
}
