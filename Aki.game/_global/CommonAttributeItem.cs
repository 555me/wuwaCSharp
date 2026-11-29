using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonAttributeItem : UiPanelBase
{
	private enum EAttrListDefine
	{
		AttrIconTexture,
		AttrNameText,
		AttrBaseValue,
		AttrAddValue,
		Toggle,
		DetailText,
		Arrow,
		ExplainContent
	}

	private CommonAttributeData? Data;

	public CommonAttributeItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action<EToggleState>(ToggleEvent)) };
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
		GetItem(7).SetUIActive(false);
		((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		extendToggle.CanExecuteChange.Bind((Func<bool>)CanClickLikeToggle);
	}

	private bool CanClickLikeToggle()
	{
		if (!string.IsNullOrEmpty(Data.DetailText))
		{
			return true;
		}
		return false;
	}

	public void ShowTemp(ScrollViewDataBase data)
	{
		CommonAttributeData commonAttributeData = (Data = (CommonAttributeData)data);
		if (!string.IsNullOrEmpty(commonAttributeData.AttrNameText))
		{
			GetText(1).SetText(commonAttributeData.AttrNameText, true);
		}
		if (!string.IsNullOrEmpty(commonAttributeData.AttrIconTexture))
		{
			((UUIItem)GetTexture(0)).SetUIActive(true);
			SetTextureByPath(commonAttributeData.AttrIconTexture, GetTexture(0));
		}
		else
		{
			((UUIItem)GetTexture(0)).SetUIActive(false);
		}
		if (!string.IsNullOrEmpty(commonAttributeData.DetailText))
		{
			GetItem(6).SetUIActive(true);
			GetText(5).SetText(commonAttributeData.DetailText, true);
		}
		else
		{
			GetItem(6).SetUIActive(false);
		}
		if (!string.IsNullOrEmpty(commonAttributeData.AttrBaseValue))
		{
			GetText(2).SetText(commonAttributeData.AttrBaseValue, true);
		}
		if (!string.IsNullOrEmpty(commonAttributeData.AttrAddValue))
		{
			GetText(3).SetText(commonAttributeData.AttrAddValue, true);
		}
		else
		{
			GetText(3).SetText("", true);
		}
	}

	protected void ToggleEvent(EToggleState bState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool uIActive = (int)bState == 1;
		((UUIItem)GetText(5)).SetUIActive(uIActive);
		GetItem(7).SetUIActive(uIActive);
	}
}
