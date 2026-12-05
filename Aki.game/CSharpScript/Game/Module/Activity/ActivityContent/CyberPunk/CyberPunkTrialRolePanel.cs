using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class CyberPunkTrialRolePanel : UiPanelBase
{
	private class EComponent
	{
		public const int RoleCard = 0;

		public const int BtnLook = 1;

		public const int BtnGoConvene = 2;

		public const int RewardScroll = 3;

		public const int RewardItem = 4;

		public const int PnlUndone = 5;

		public const int BtnClaimReward = 6;

		public const int PnlDone = 7;

		public const int BtnConfirmTrial = 8;
	}

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private int TrialId;

	private int TrialActivityId;

	private int CyberPunkActivityId;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickLook));
		num++;
		span2[num] = (2, new Action(OnClickGoConvene));
		num++;
		span2[num] = (6, new Action(OnClickClaimReward));
		num++;
		span2[num] = (8, new Action(OnClickConfirmTrial));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		Func<CommonItemSmallItemGrid> gridProxyCreateFunction = CreateRewardItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		EventSystem.Instance.Add<int>(EEventName.OnTrialRoleDataChanged, OnStateChange);
	}

	public void SetData(int trialId, int trialActivityId, int cyberPunkActivityId)
	{
		TrialId = trialId;
		TrialActivityId = trialActivityId;
		CyberPunkActivityId = cyberPunkActivityId;
	}

	public void RefreshPanel()
	{
		if (TrialId > 0)
		{
			RefreshRoleCard();
			RefreshRewardList();
			RefreshState();
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnTrialRoleDataChanged, OnStateChange);
	}

	private void RefreshRoleCard()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleTrialInfoById.GetConfig(TrialId, true);
		if (!config.HasValue)
		{
			return;
		}
		RoleConfig instance = RoleConfig.Instance;
		RoleTrialInfo value = config.Value;
		if (instance.GetRoleConfig(value.RoleId).HasValue)
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIButtonComponent? button = GetButton(2);
			bool flag = FunctionModel.Instance.IsOpen(EFunctionType.Gacha);
			if (button != null)
			{
				UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
				value = config.Value;
				val.SetUIActive((value.GachaId > 0) & flag);
			}
		}
	}

	private void RefreshRewardList()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleTrialInfoById.GetConfig(TrialId, true);
		if (!config.HasValue)
		{
			return;
		}
		List<TItem> list = new List<TItem>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			RoleTrialInfo value = config.Value;
			if (num2 >= value.RewardItemLength)
			{
				break;
			}
			value = config.Value;
			DicIntInt value2 = value.RewardItem(num).Value;
			int key = value2.Key;
			int value3 = value2.Value;
			list.Add(new TItem(new InventoryDefine.GetItemData(key, 0), value3));
			num++;
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		bool uIActive = list.Count > 0;
		if (scrollViewWithScrollbar != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetUIActive(uIActive);
		}
		RewardScrollView?.RefreshByData(list);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => ActivityModel.Instance.GetActivityById(TrialActivityId) is ActivityRoleTrialData activityRoleTrialData && activityRoleTrialData.GetRewardStateByRoleId(TrialId) == ERoleTrialRewardState.FinishedAndClaimed
		};
	}

	private void RefreshState()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityModel.Instance.GetActivityById(TrialActivityId) is ActivityRoleTrialData activityRoleTrialData)
		{
			ERoleTrialRewardState rewardStateByRoleId = activityRoleTrialData.GetRewardStateByRoleId(TrialId);
			bool flag = rewardStateByRoleId == ERoleTrialRewardState.FinishedAndClaimed;
			bool flag2 = rewardStateByRoleId == ERoleTrialRewardState.FinishedAndUnClaimed;
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(!flag && !flag2);
			}
			UUIButtonComponent? button = GetButton(6);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag2);
			}
		}
	}

	private void OnStateChange(int trialId)
	{
		if (trialId == TrialId)
		{
			RefreshState();
		}
	}

	private void OnClickLook()
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleTrialInfoById.GetConfig(TrialId, true);
		if (!config.HasValue)
		{
			return;
		}
		(ActivityModel.Instance.GetActivityById(TrialActivityId) as ActivityRoleTrialData)?.SetRoleTrialState(ERoleTrialFlowState.RolePreview);
		HashSet<int> hashSet = new HashSet<int>();
		IReadOnlyList<EdgeRunnerTrial> readOnlyList = CyberPunkConfig.Instance?.GetTrialRoleListByCyberPunkActivityId(CyberPunkActivityId);
		RoleTrialInfo value;
		if (readOnlyList != null)
		{
			foreach (EdgeRunnerTrial item in readOnlyList)
			{
				EdgeRunnerTrial current = item;
				Nullable config2 = ConfigRoleTrialInfoById.GetConfig(current.Id, true);
				if (config2.HasValue)
				{
					value = config2.Value;
					if (value.TrialRoleId != 0)
					{
						value = config2.Value;
						hashSet.Add(value.TrialRoleId);
					}
				}
			}
		}
		if (hashSet.Count <= 0)
		{
			value = config.Value;
			hashSet.Add(value.TrialRoleId);
		}
		RoleController instance = RoleController.Instance;
		value = config.Value;
		instance.OpenRoleMainView(ERoleAgentType.Preview, value.TrialRoleId, new List<int>(hashSet));
	}

	private void OnClickGoConvene()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleTrialInfoById.GetConfig(TrialId, true);
		if (!config.HasValue)
		{
			return;
		}
		RoleTrialInfo value = config.Value;
		if (value.GachaId > 0)
		{
			GachaModel instance = GachaModel.Instance;
			value = config.Value;
			if (!instance.CheckGachaValidByGachaId(value.GachaId))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_1400017_Text");
				return;
			}
			GachaController instance2 = GachaController.Instance;
			value = config.Value;
			instance2.OpenGachaView(value.GachaId);
		}
	}

	private void OnClickClaimReward()
	{
		if (!ConfigRoleTrialInfoById.GetConfig(TrialId, true).HasValue)
		{
			return;
		}
		TrialRoleRewardRequest val = TrialRoleRewardRequest.Create();
		val.RoleId = TrialId;
		Net.Instance.Call((ERequestMessageId)22659, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			TrialRoleRewardResponse val2 = (TrialRoleRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26824);
				}
				else if (ActivityModel.Instance.GetActivityById(TrialActivityId) is ActivityRoleTrialData activityRoleTrialData)
				{
					activityRoleTrialData.SetRewardStateByRoleId(TrialId, ERoleTrialRewardState.FinishedAndClaimed);
					RefreshState();
					RefreshRewardList();
					EventSystem.Instance.Emit(EEventName.OnTrialRoleDataChanged, TrialId);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, CyberPunkActivityId);
				}
			}
		}), 0);
	}

	private void OnClickClaimRewardBtn(int _)
	{
		OnClickClaimReward();
	}

	private void OnClickConfirmTrial()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleTrialInfoById.GetConfig(TrialId, true);
		if (!config.HasValue)
		{
			return;
		}
		RoleTrialInfo value = config.Value;
		if (value.InstanceId == 0)
		{
			return;
		}
		if (RoleModel.Instance.IsInRoleTrial)
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
			return;
		}
		ActivityRoleTrialData trialData = ActivityModel.Instance.GetActivityById(TrialActivityId) as ActivityRoleTrialData;
		trialData?.SetRoleTrialState(ERoleTrialFlowState.RoleInstance);
		ActivityRoleTrialController instance = ActivityRoleTrialController.Instance;
		value = config.Value;
		UniTaskExtensions.ContinueWith<bool>(instance.EnterRoleTrialDungeonDirectly(value.InstanceId, TrialActivityId, TrialId), (Action<bool>)((bool success) =>
		{
			if (!success && trialData != null)
			{
				trialData.SetRoleTrialState(ERoleTrialFlowState.ActivityOn);
			}
		}));
	}

	private void OnClickConfirmTrialBtn(int _)
	{
		OnClickConfirmTrial();
	}
}
