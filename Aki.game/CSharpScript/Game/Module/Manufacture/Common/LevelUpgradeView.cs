using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class LevelUpgradeView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class ELevelUpgradeDefine
	{
		public const int NameText = 0;

		public const int InfoText = 1;

		public const int SumExpText = 2;

		public const int ExpBarSprite = 3;

		public const int ConfirmButton = 4;

		public const int LeftButton = 5;

		public const int RightButton = 6;

		public const int RewardItemHorizontalLayout = 7;

		public const int RewardLayoutItem = 8;

		public const int TypeIconTexture = 9;

		public const int RewardItem = 10;

		public const int PnlStar = 11;

		public const int TxtConfirm = 12;

		public const int RedDot = 13;

		public const int MaskBtn = 14;

		public const int BackBtn = 15;
	}

	private GenericLayout<LevelRewardItem, IRewardData>? RewardItemLayout;

	private List<IRewardData>? TmpRewardItem;

	private bool IsFirstShow = true;

	private GenericLayoutNew<StarItem>? StarLayout;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClick));
		num++;
		span2[num] = (5, new Action(OnLeft));
		num++;
		span2[num] = (6, new Action(OnRight));
		num++;
		span2[num] = (14, new Action(OnClickBtn));
		num++;
		span2[num] = (15, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		if (RewardItemLayout != null)
		{
			RewardItemLayout.ClearChildren();
			RewardItemLayout = null;
		}
		StarLayout.ClearChildren();
	}

	protected override void OnBeforeShow()
	{
		RefreshConfirmButton();
		ChildPopView?.PopItem?.SetTexBgVisible(bVisible: false);
	}

	protected override void OnStart()
	{
		RewardItemLayout = new GenericLayout<LevelRewardItem, IRewardData>((UUILayoutBase)(object)GetHorizontalLayout(7), InitReward);
		TmpRewardItem = new List<IRewardData>();
		LguiUtil.Instance.SetLocalText(GetText(12), "ComposeUpgradeButtonText");
		StarLayout = new GenericLayoutNew<StarItem>((UUILayoutBase)(object)GetHorizontalLayout(11), OnCreateStarProxy);
		((UUISelectableComponent)GetButton(4)).SetCanClickWhenDisable(true);
		EventSystem.Instance.Emit(EEventName.SwitchViewType, EViewType.LevelViewType);
		if (IsFirstShow)
		{
			IsFirstShow = false;
		}
		CommonManager.Instance.SetSelectedLevel(CommonManager.Instance.GetCurrentRewardLevel().Value);
		RedDotController.Instance.BindRedDot(ERedDotName.ComposeReagentProduction, GetItem(13));
		Refresh();
	}

	private ILayoutItem<StarItem>? OnCreateStarProxy(object data, UUIItem uiItem, int index)
	{
		if (!(data is bool state))
		{
			return null;
		}
		StarItem starItem = new StarItem();
		starItem.CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		starItem.SetState(state);
		return new LayoutItem<StarItem>
		{
			Key = index,
			Value = starItem
		};
	}

	private LevelRewardItem InitReward()
	{
		return new LevelRewardItem();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpgradeComposeLevel, (Action)ShowRewardView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OpenView);
		EventSystem.Instance.Add(EEventName.SwitchComposeType, (Action)SwitchComposeType);
	}

	protected override void OnRemoveEventListener()
	{
		if (!IsFirstShow)
		{
			EventSystem.Instance.Remove(EEventName.UpgradeComposeLevel, (Action)ShowRewardView);
		}
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OpenView));
		EventSystem.Instance.Remove(EEventName.SwitchComposeType, (Action)SwitchComposeType);
	}

	private void ShowRewardView()
	{
		if (TmpRewardItem.Count != 0)
		{
			Update();
		}
	}

	private void OpenView(EUiViewName uiView, int viewId)
	{
		if (uiView == EUiViewName.WorldMapView)
		{
			CloseMe();
		}
	}

	private void SwitchComposeType()
	{
		CloseMe();
		if (UiManager.Instance.IsViewOpen(EUiViewName.ItemTipsView))
		{
			UiManager.Instance.CloseView(EUiViewName.ItemTipsView);
		}
	}

	private void Update()
	{
		CommonManager.Instance.SetSelectedLevel(CommonManager.Instance.GetCurrentRewardLevel().Value);
		Refresh();
	}

	private void Refresh()
	{
		RefreshTypeIconSprite();
		RefreshName();
		RefreshInfo();
		RefreshLevel();
		RefreshSumExp();
		RefreshExpBarSprite();
		RefreshConfirmButton();
		RefreshRewardList();
		RefreshLeftAndRightButtonEnable();
		RefreshRewardItem();
		RefreshRedDotVisible();
	}

	private void RefreshTypeIconSprite()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_ComposeType");
		SetTextureByPath(resourcePath, GetTexture(9));
	}

	private void RefreshName()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable composeLevelByLevel = CommonManager.Instance.GetComposeLevelByLevel(CommonManager.Instance.GetSelectedLevel().Value);
		ComposeConfig instance = ComposeConfig.Instance;
		SynthesisLevel value = composeLevelByLevel.Value;
		string localText = instance.GetLocalText(value.Name);
		GetText(0).SetText(localText, true);
	}

	private void RefreshInfo()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable composeLevelByLevel = CommonManager.Instance.GetComposeLevelByLevel(CommonManager.Instance.GetSelectedLevel().Value);
		ComposeConfig instance = ComposeConfig.Instance;
		SynthesisLevel value = composeLevelByLevel.Value;
		string localText = instance.GetLocalText(value.AttributesDescription);
		GetText(1).SetText(localText, true);
	}

	private void RefreshLevel()
	{
		List<bool> list = new List<bool>(new bool[CommonManager.Instance.GetComposeMaxLevel().Value]);
		for (int i = 0; i < CommonManager.Instance.GetSelectedLevel().Value; i++)
		{
			list[i] = true;
		}
		StarLayout.RebuildLayoutByDataNew(list);
	}

	private void RefreshSumExp()
	{
		int value = CommonManager.Instance.GetCurrentRewardTotalProficiency().Value;
		string text = "";
		if (CommonManager.Instance.GetSelectedLevel().Value == CommonManager.Instance.GetComposeMaxLevel().Value)
		{
			text = "MAX";
		}
		else
		{
			int? sumExpByLevel = CommonManager.Instance.GetSumExpByLevel(CommonManager.Instance.GetSelectedLevel().Value);
			text = $"{value}/{sumExpByLevel}";
		}
		GetText(2).SetText(text, true);
	}

	private void RefreshExpBarSprite()
	{
		int value = CommonManager.Instance.GetCurrentRewardTotalProficiency().Value;
		int? sumExpByLevel = CommonManager.Instance.GetSumExpByLevel(CommonManager.Instance.GetSelectedLevel().Value);
		double num = MathUtils.Instance.GetFloatPointFloor((float)value / (float)sumExpByLevel.Value, 3);
		num = ((num > 1.0) ? 1.0 : num);
		GetSprite(3).SetFillAmount((float)num);
	}

	private void RefreshConfirmButton()
	{
		int value = CommonManager.Instance.GetComposeMaxLevel().Value;
		int value2 = CommonManager.Instance.GetCurrentRewardLevel().Value;
		int value3 = CommonManager.Instance.GetSelectedLevel().Value;
		AActor owner = ((UActorComponent)GetButton(4)).GetOwner();
		AUIBaseActor val = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		val.GetUIItem().SetUIActive(true);
		if (value2 >= value || value3 >= value || value3 < value2)
		{
			val.GetUIItem().SetUIActive(false);
			return;
		}
		int value4 = CommonManager.Instance.GetCurrentRewardTotalProficiency().Value;
		int value5 = CommonManager.Instance.GetSumExpByLevel(CommonManager.Instance.GetSelectedLevel().Value).Value;
		((UUISelectableComponent)GetButton(4)).SetSelfInteractive(value4 >= value5 && value2 < value);
	}

	private void RefreshRewardList()
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		TmpRewardItem.Clear();
		int value = CommonManager.Instance.GetDropIdByLevel(CommonManager.Instance.GetSelectedLevel().Value).Value;
		if (value == -1)
		{
			GetItem(8).SetUIActive(false);
			return;
		}
		GetItem(8).SetUIActive(true);
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(value);
		if (dropPackage.HasValue)
		{
			int num = 0;
			while (true)
			{
				int num2 = num;
				DropPackage value2 = dropPackage.Value;
				if (num2 >= value2.DropPreviewLength)
				{
					break;
				}
				value2 = dropPackage.Value;
				Nullable val = value2.DropPreview(num);
				if (val.HasValue)
				{
					List<IRewardData>? tmpRewardItem = TmpRewardItem;
					IRewardData rewardData = new IRewardData();
					DicIntInt value3 = val.Value;
					rewardData.RewardId = value3.Key;
					value3 = val.Value;
					rewardData.Count = value3.Value;
					rewardData.IsGet = CommonManager.Instance.GetSelectedLevel().Value < CommonManager.Instance.GetCurrentRewardLevel().Value;
					tmpRewardItem.Add(rewardData);
				}
				num++;
			}
		}
		RewardItemLayout.RefreshByData(TmpRewardItem);
	}

	private void RefreshLeftAndRightButtonEnable()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)GetButton(5)).GetOwner();
		UActorComponent componentByClass = ((owner is AUIBaseActor) ? owner : null).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		((UUIItem)((componentByClass is UUIItem) ? componentByClass : null)).SetUIActive(CommonManager.Instance.GetSelectedLevel().Value != 1);
		AActor owner2 = ((UActorComponent)GetButton(6)).GetOwner();
		UActorComponent componentByClass2 = ((owner2 is AUIBaseActor) ? owner2 : null).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		((UUIItem)((componentByClass2 is UUIItem) ? componentByClass2 : null)).SetUIActive(CommonManager.Instance.GetSelectedLevel().Value != CommonManager.Instance.GetComposeMaxLevel().Value);
	}

	private void RefreshRewardItem()
	{
		GetItem(10).SetUIActive(CommonManager.Instance.GetSelectedLevel().Value != CommonManager.Instance.GetComposeMaxLevel().Value);
	}

	private void RefreshRedDotVisible()
	{
		int value = CommonManager.Instance.GetCurrentRewardLevel().Value;
		int value2 = CommonManager.Instance.GetSelectedLevel().Value;
		if (value == value2)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.ComposeReagentProduction, GetItem(13));
			return;
		}
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ComposeReagentProduction, GetItem(13));
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void OnClick()
	{
		if (((UUISelectableComponent)GetButton(4)).GetSelfInteractive())
		{
			CommonManager.Instance.SendLevelRewardRequest();
		}
		else
		{
			GenericPromptController.Instance.ShowPromptByCode("ComposeUpgrade");
		}
	}

	private void OnLeft()
	{
		CommonManager.Instance.SetSelectedLevel(CommonManager.Instance.GetSelectedLevel().Value - 1);
		Refresh();
	}

	private void OnRight()
	{
		CommonManager.Instance.SetSelectedLevel(CommonManager.Instance.GetSelectedLevel().Value + 1);
		Refresh();
	}

	private void OnClickBtn()
	{
		CloseMe();
	}
}
