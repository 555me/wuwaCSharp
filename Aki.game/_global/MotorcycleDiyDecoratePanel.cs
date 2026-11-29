using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleDiyDecoratePanel : UiPanelBase
{
	private class EMotorDecorateComponent
	{
		public const int BtnEnter = 0;

		public const int TxtTitle = 1;

		public const int MotorPartItemScroll = 2;

		public const int Content = 3;

		public const int MotorPartItem = 4;

		public const int NewItem = 5;

		public const int LockItem = 6;
	}

	private GenericLayout<MotorcycleDiyOutlookBoxItem, MotorcycleDiyOutlookBoxItemData>? PartBoxItemLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnEnterClick)) };
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(3);
		Func<MotorcycleDiyOutlookBoxItem> gridProxyCreateFunction = CreatePartBoxItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		PartBoxItemLayout = new GenericLayout<MotorcycleDiyOutlookBoxItem, MotorcycleDiyOutlookBoxItemData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		SetEditable(isEditable: true);
	}

	private MotorcycleDiyOutlookBoxItem CreatePartBoxItem()
	{
		return new MotorcycleDiyOutlookBoxItem();
	}

	public void Refresh(List<int> decorationIdList)
	{
		List<MotorcycleDiyOutlookBoxItemData> list = new List<MotorcycleDiyOutlookBoxItemData>(decorationIdList.Count);
		for (int i = 0; i < decorationIdList.Count; i++)
		{
			list.Add(new MotorcycleDiyOutlookBoxItemData(EOutlookType.Decoration, decorationIdList[i], i));
		}
		PartBoxItemLayout.RefreshByData(list);
		GetItem(5).SetUIActive(MotorcycleDiyModel.Instance.RedDotHasNewDecorationByAnyPartVisible());
	}

	public void SetEditable(bool isEditable)
	{
		GetItem(6).SetUIActive(!isEditable);
		GetItem(2).SetUIActive(isEditable);
	}

	private void OnBtnEnterClick()
	{
		MotorcycleDiyModel.Instance.ResetSelectedItemInfo();
		OpenMotorcycleDiyRootViewData param = new OpenMotorcycleDiyRootViewData
		{
			OpenTabView = EUiTabViewName.MotorcycleDiyDecorationTabView,
			PartTabIndex = 1,
			IsNeedResetMotor = true
		};
		UiManager.Instance.OpenView(EUiViewName.MotorcycleDiyRootView, param);
	}
}
