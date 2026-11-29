using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

internal class RhythmShipLinkageBtnItem : UiPanelBase
{
	public Action? OnClickLinkageBtnCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickLinkageBtn)) };
	}

	public void RefreshItem(bool isToLinkage)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(isToLinkage ? "T_IconRhythmShipLevelPic02" : "T_IconRhythmShipLevelPic01");
		SetTextureByPath(resourcePath, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), isToLinkage ? "RhythmShipLevelToLinkageArea" : "RhythmShipLevelToNormalArea");
	}

	private void OnClickLinkageBtn()
	{
		OnClickLinkageBtnCallBack?.Invoke();
	}
}
