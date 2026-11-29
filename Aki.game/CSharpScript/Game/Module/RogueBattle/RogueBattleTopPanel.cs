using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleTopPanel : UiPanelBase
{
	private PopupCaptionItem? PopupCaptionItem;

	public Action? CloseCallback;

	public Action? ClickDetailCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(BackBtn)),
			(2, new Action<EToggleState>(TabBtn)),
			(4, new Action(TotalInfoBtn))
		};
	}

	protected override void OnStart()
	{
		PopupCaptionItem = new PopupCaptionItem(GetItem(0));
		PopupCaptionItem.SetCloseBtnActive(state: false);
		PopupCaptionItem.SetHelpBtnActive(state: false);
	}

	protected override void OnBeforeShow()
	{
		RefreshTabBtn();
	}

	public void RefreshTabBtn()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(RogueBattleModel.Instance.DescMode == EDescModel.SIMPLE);
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		CloseCallback = null;
	}

	public void RefreshSelectTipsText(string selectTipsText, bool isUseTypeB = false, params object[] args)
	{
		if (isUseTypeB)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(6), selectTipsText, args);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), selectTipsText, args);
		}
	}

	public void EmptySelectTipsText()
	{
		GetText(5).SetText(string.Empty, true);
	}

	private void BackBtn()
	{
		CloseCallback?.Invoke();
	}

	private void TabBtn(EToggleState state)
	{
		RogueBattleModel.Instance.ChangeDescMode();
	}

	public UUIItem? GetCostItemByIndex(int index)
	{
		List<CommonCurrencyItem> list = PopupCaptionItem?.GetCurrencyItemList();
		if (list != null && list.Count > index)
		{
			return list[index].GetRootItem();
		}
		return null;
	}

	public void SetCloseBtnActive(bool isActive)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		PopupCaptionItem?.SetCloseBtnActive(isActive);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(isActive);
	}

	private void TotalInfoBtn()
	{
		ClickDetailCallback?.Invoke();
	}
}
