using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PayShopRecommendSwitchItem : CommonTabItemBase, ITabViewRegister
{
	private class EPayShopSwitchItem
	{
		public const int Name = 0;

		public const int SwitchToggle = 1;

		public const int RedDot = 2;

		public const int TextureImage = 3;
	}

	private ERedDotName? RedDotName;

	private int TabId;

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		span[num2] = (3, typeof(UUITexture));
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
	}

	public void UpdateTitle(string title)
	{
		GetText(0).SetText(title, true);
	}

	public void UpdateTabImage(string tabImage)
	{
		SetTextureByPath(tabImage, GetTexture(3));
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
