using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class ShipSkinView : UiViewBase
{
	private class EComponentDefine
	{
		public const int TitleText = 0;

		public const int DesText = 1;

		public const int ShipSkinScrollView = 2;

		public const int ShipSkinLoopScrollItem = 3;

		public const int ShipSkinNameText = 4;

		public const int EffectText = 5;

		public const int ConfirmBtn = 6;

		public const int LockItem = 7;

		public const int LockText = 8;
	}

	private GenericScrollViewNew<ShipSkinItem, int>? ScrollView;

	private UUIExtendToggle? CurrentSelectToggle;

	private int SelectShipSkinId;

	public ShipSkinView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickConfirmBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		ScrollView = new GenericScrollViewNew<ShipSkinItem, int>(GetScrollViewWithScrollbar(2), OnCreateGrid);
		IReadOnlyList<FishingShipSkin> allFishingSkinConfig = FishingConfig.Instance.GetAllFishingSkinConfig();
		List<int> list = new List<int>();
		foreach (FishingShipSkin item in allFishingSkinConfig)
		{
			FishingShipSkin current = item;
			list.Add(current.Id);
		}
		ScrollView.RefreshByData(list, () =>
		{
			SelectShipSkinId = FishingModel.Instance.CurrentShipSkin;
			List<ShipSkinItem> scrollItemList = ScrollView.GetScrollItemList();
			foreach (ShipSkinItem item2 in scrollItemList)
			{
				if (item2.SkinId == SelectShipSkinId)
				{
					item2.SelectToggle();
					return;
				}
			}
			((scrollItemList.Count > 0) ? scrollItemList[0] : null)?.SelectToggle();
		});
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.FishingShipSkinChangeSuccess, (Action)FishingShipSkinChangeSuccess);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FishingShipSkinChangeSuccess, (Action)FishingShipSkinChangeSuccess);
	}

	private void FishingShipSkinChangeSuccess()
	{
		CloseMe();
	}

	private void RefreshView(int skinId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		SelectShipSkinId = skinId;
		FishingShipSkin fishingShipSkinConfig = FishingConfig.Instance.GetFishingShipSkinConfig(skinId);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), fishingShipSkinConfig.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), fishingShipSkinConfig.DesText);
		if (FishingModel.Instance.UnlockShipSkin.Contains(SelectShipSkinId))
		{
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(true);
			GetItem(7).SetUIActive(false);
		}
		else
		{
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
			GetItem(7).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), fishingShipSkinConfig.LockText);
		}
		ReadItemNewFlag();
	}

	private ShipSkinItem OnCreateGrid()
	{
		return new ShipSkinItem
		{
			ClickFunc = OnClickShipSkinItem
		};
	}

	private void OnClickShipSkinItem(UUIExtendToggle toggle, int skinId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
		if (currentSelectToggle != null)
		{
			currentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		RefreshView(skinId);
	}

	private void OnClickConfirmBtn()
	{
		FishingController.Instance.RequestFishingShipSkinChange(SelectShipSkinId);
	}

	private void ReadItemNewFlag()
	{
		if (FishingModel.Instance.UnlockShipSkin.Contains(SelectShipSkinId))
		{
			NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.FishingShipSkinRecord, SelectShipSkinId);
			NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.FishingShipSkinRecord);
			EventSystem.Instance.Emit(EEventName.FishingShipSkinClick);
		}
	}
}
