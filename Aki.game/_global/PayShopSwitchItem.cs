using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PayShopSwitchItem : CommonTabItemBase, ITabViewRegister
{
	private class EPayShopSwitchItem
	{
		public const int Name = 0;

		public const int SwitchToggle = 1;

		public const int RedDot = 2;

		public const int SpriteTransitionNum = 3;

		public const int TextureBg = 4;

		public const int CountDownItem = 5;

		public const int CountDownText = 6;
	}

	private ERedDotName? RedDotName;

	private int TabId;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggleSpriteTransition));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnExtendToggleToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		OnRefresh(data, isSelected, gridIndex);
		((ULGUIBehaviour)GetTabToggle()).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetTabToggle()).RootUIComp.Get().SetUIActive(true);
	}

	protected override void OnStart()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		GetExtendToggle(1).SetToggleState((EToggleState)0, false, false, false);
	}

	protected override void OnBeforeHide()
	{
		UnBindRedDot();
	}

	public void RegisterViewModule(UiTabViewBase tabView)
	{
		tabView.AddUiTabViewBehavior<UiTabSequence>().SetRootItem(tabView);
	}

	private void OnExtendToggleToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectedCallBack(GridIndex);
		}
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleStateForce(state, bFire, false, false);
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		if (data.Data != null)
		{
			UpdateTabIcon(data.Data.GetIcon());
		}
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(1);
	}

	public void UpdateView(PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		PayShopTabData payShopTabDataByPayShopIdAndTabId = PayShopModel.Instance.GetPayShopTabDataByPayShopIdAndTabId(payShopId, tabId);
		GetText(0).SetText((payShopTabDataByPayShopIdAndTabId != null) ? payShopTabDataByPayShopIdAndTabId.Name : "", true);
		RootItem.SetUIActive(payShopTabDataByPayShopIdAndTabId?.Enable ?? false);
		RefreshSpriteBg(payShopId, tabId);
		RefreshTextureBg(payShopId, tabId);
		RefreshCountDown(payShopId, tabId);
	}

	private void RefreshSpriteBg(PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		PayShopTabData payShopTabDataByPayShopIdAndTabId = PayShopModel.Instance.GetPayShopTabDataByPayShopIdAndTabId(payShopId, tabId);
		if (payShopTabDataByPayShopIdAndTabId == null || !(payShopTabDataByPayShopIdAndTabId.SpriteBgPath != ""))
		{
			return;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(payShopTabDataByPayShopIdAndTabId.SpriteBgPath);
		ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(resourcePath, (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject? sprite, string _) =>
		{
			if (sprite != null)
			{
				UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(3);
				if (uiExtendToggleSpriteTransition != null)
				{
					uiExtendToggleSpriteTransition.SetStateSprite((EToggleTransitionState)3, sprite, false);
				}
				UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition2 = GetUiExtendToggleSpriteTransition(3);
				if (uiExtendToggleSpriteTransition2 != null)
				{
					uiExtendToggleSpriteTransition2.SetStateSprite((EToggleTransitionState)5, sprite, false);
				}
				UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition3 = GetUiExtendToggleSpriteTransition(3);
				if (uiExtendToggleSpriteTransition3 != null)
				{
					uiExtendToggleSpriteTransition3.SetStateSprite((EToggleTransitionState)4, sprite, false);
				}
			}
		}), (EResourceLoadPriority)100, MemoryTag);
	}

	private void RefreshTextureBg(PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		UUITexture texture = GetTexture(4);
		PayShopTabData payShopTabDataByPayShopIdAndTabId = PayShopModel.Instance.GetPayShopTabDataByPayShopIdAndTabId(payShopId, tabId);
		if (payShopTabDataByPayShopIdAndTabId != null && payShopTabDataByPayShopIdAndTabId.TextureBgPath != "")
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(payShopTabDataByPayShopIdAndTabId.TextureBgPath);
			SetTextureByPath(resourcePath, texture);
			((UUIItem)texture).SetUIActive(true);
		}
		else
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	public void RefreshCountDown(PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		UUIItem item = GetItem(5);
		UUIText text = GetText(6);
		PayShopTabData payShopTabDataByPayShopIdAndTabId = PayShopModel.Instance.GetPayShopTabDataByPayShopIdAndTabId(payShopId, tabId);
		if (payShopTabDataByPayShopIdAndTabId != null)
		{
			long beginTime = payShopTabDataByPayShopIdAndTabId.BeginTime;
			long endTime = payShopTabDataByPayShopIdAndTabId.EndTime;
			double serverTime = TimeUtil.Instance.GetServerTime();
			if (serverTime >= (double)beginTime && serverTime <= (double)endTime)
			{
				item.SetUIActive(true);
				double remainTime = (double)endTime - serverTime;
				string countDownTextFormat = TimeUtil.Instance.GetCountDownTextFormat10(remainTime);
				text.SetText(countDownTextFormat, true);
			}
			else
			{
				item.SetUIActive(false);
				text.SetText("", true);
			}
		}
		else
		{
			item.SetUIActive(false);
			text.SetText("", true);
		}
	}

	public void UpdateTitle(string title)
	{
		GetText(0).SetText(title, true);
	}

	public void BindRedDot(ERedDotName redDotName, int tabId = 0)
	{
		UnBindRedDot();
		UUIItem item = GetItem(2);
		RedDotName = redDotName;
		TabId = tabId;
		RedDotController.Instance.BindRedDot(redDotName, item, null, tabId);
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(2), TabId);
			RedDotName = null;
			TabId = 0;
		}
	}
}
