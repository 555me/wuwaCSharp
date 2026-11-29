using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionAssembleTopItem : UiPanelBase
{
	private GenericLayout<VisionAssembleSuitItem, VisionAssembleSuitItemData>? Layout;

	private Action? ClickReNameCallBack;

	private bool ShowReNameBtn = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnClickReNameBtn)) };
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<VisionAssembleSuitItem, VisionAssembleSuitItemData>((UUILayoutBase)(object)GetHorizontalLayout(3), InitItem);
		VisionEquipGroupModel.Instance.SaveVisionGroupFirstOpenState(state: false);
	}

	private void OnClickReNameBtn()
	{
		ClickReNameCallBack?.Invoke();
	}

	private VisionAssembleSuitItem InitItem()
	{
		return new VisionAssembleSuitItem();
	}

	public void SetReBtnActive(bool state)
	{
		ShowReNameBtn = state;
	}

	public void BindClickReNameCallBack(Action callBack)
	{
		ClickReNameCallBack = callBack;
	}

	public void Refresh(VisionAssembleTopData? data)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			SetActive(visibility: false);
			return;
		}
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(ShowReNameBtn && data.Index >= 0);
		SetActive(visibility: true);
		GetText(0).SetText(data.Name, true);
		string text = ((data.Index >= 0) ? (data.Index + 1).ToString() : "");
		if (data.Index == -1)
		{
			text = "";
		}
		else if (text.Length < 2)
		{
			text = "0" + text;
		}
		GetText(1).SetText(text, true);
		int maxCost = PhantomBattleModel.Instance.GetMaxCost();
		GetText(2).SetText($"{data.Cost}/{maxCost}", true);
		Layout?.RefreshByData(data.SuitList);
	}
}
