using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Encircle;
using Aki.Game.Module.Activity.ActivityContent.Tetris.View;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.ExploreLevel;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

[Controller(0)]
public class ItemRewardController : UiControllerBase
{
	protected int[]? RewardViewReasonArray;

	private int SoarStrengthItemId;

	private readonly Queue<(RewardItemData[], int)> ExploreRewardQueue = new Queue<(RewardItemData[], int)>(4);

	private static ItemRewardController? _Instance;

	public static ItemRewardController Instance => _Instance;

	protected override bool OnInit()
	{
		SoarStrengthItemId = ConfigCommonParamById.GetIntConfig("FlyStrengthItemId").Value;
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)19875, (Action<IMessage, CallbackStatus>)OnMsgItemObtainNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)19875);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnItemRewardNotify, (Delegate)new Action<ItemRewardNotify>(OnItemRewardNotify));
		EventSystem.Instance.Add(EEventName.OnExploreRewardShowEnd, (Action)OnExploreLevelRewardViewShowEnd);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnItemRewardNotify, (Delegate)new Action<ItemRewardNotify>(OnItemRewardNotify));
		EventSystem.Instance.Remove(EEventName.OnExploreRewardShowEnd, (Action)OnExploreLevelRewardViewShowEnd);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
	}

	private void OnWorldDone()
	{
		List<RewardData<ICommonRewardInfo>> cacheCommonRewardDataList = ItemRewardModel.Instance.CacheCommonRewardDataList;
		if (cacheCommonRewardDataList.Count > 0)
		{
			Open(cacheCommonRewardDataList[0]);
		}
	}

	public int[] GetRewardViewReasonArray()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (RewardViewReasonArray != null)
		{
			return RewardViewReasonArray;
		}
		RewardViewReasonArray = new int[0];
		IReadOnlyList<RewardViewFromSource>? allRewardViewFromSourceConfig = ItemRewardConfig.Instance.GetAllRewardViewFromSourceConfig();
		List<int> list = new List<int>();
		foreach (RewardViewFromSource item in allRewardViewFromSourceConfig)
		{
			RewardViewFromSource current = item;
			list.Add(current.RewardSourceId);
		}
		RewardViewReasonArray = list.ToArray();
		return RewardViewReasonArray;
	}

	private void ApplyDailyActivityLivenessUnionExpSplitForDisplay(int reasonId, ItemRewardNotify? notify, List<RewardItemData> rewardItemDataList)
	{
		if (reasonId != 19600 || !DailyActivityModel.Instance.TryGetActiveLivenessUnionExpBonusSplitRule(out var _))
		{
			return;
		}
		MapField<int, RewardItemInfoList> val = ((notify != null) ? notify.RewardItems : null);
		if (val != null)
		{
			foreach (KeyValuePair<int, RewardItemInfoList> item2 in val)
			{
				if (item2.Key == 0)
				{
					continue;
				}
				RewardItemInfoList value = item2.Value;
				RepeatedField<RewardItemInfo> val2 = ((value != null) ? value.ItemList : null);
				if (val2 == null || val2.Count == 0)
				{
					continue;
				}
				bool flag = false;
				foreach (RewardItemInfo item3 in val2)
				{
					if (item3.ItemId == 1)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					return;
				}
			}
		}
		bool flag2 = false;
		foreach (RewardItemData rewardItemData3 in rewardItemDataList)
		{
			if (rewardItemData3.ConfigId == 1 && rewardItemData3.GetDropItemType() == EDropItemType.Activity)
			{
				flag2 = true;
				break;
			}
		}
		if (flag2)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < rewardItemDataList.Count; i++)
		{
			RewardItemData rewardItemData = rewardItemDataList[i];
			if (rewardItemData.ConfigId == 1 && rewardItemData.GetDropItemType() == EDropItemType.Normal)
			{
				if (num >= 0)
				{
					return;
				}
				num = i;
			}
		}
		if (num >= 0)
		{
			RewardItemData rewardItemData2 = rewardItemDataList[num];
			int count = rewardItemData2.Count;
			int num2 = count / 2;
			int num3 = count - num2;
			if (num3 > 0 && num2 > 0)
			{
				rewardItemData2.Count = num2;
				RewardItemData item = new RewardItemData(1, num3, rewardItemData2.UniqueId, EDropItemType.Activity, isDailyActivityReward: true);
				rewardItemDataList.Add(item);
			}
		}
	}

	private void OnItemRewardNotify(ItemRewardNotify notify)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Invalid comparison between Unknown and I4
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Invalid comparison between Unknown and I4
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		MapField<int, RewardItemInfoList> rewardItems = notify.RewardItems;
		ICollection<int> keys = rewardItems.Keys;
		if (rewardItems == null || keys == null)
		{
			return;
		}
		int reason = notify.Reason;
		bool isDailyActivityReward = reason == 19600;
		Nullable val = ((Array.IndexOf(GetRewardViewReasonArray(), reason) >= 0) ? ItemRewardConfig.Instance.GetRewardViewFromSourceConfig(reason) : ((Nullable)null));
		RewardViewFromSource value;
		if (val.HasValue)
		{
			value = val.Value;
			if (value.RewardNotifyNotTrick)
			{
				Log instance = Log.Instance;
				value = val.Value;
				(string, object) reference = ("rewardViewConfig", value.Id);
				instance.Info((ELogModule)63, (ELogAuthor)5, "[ItemRewardController]当掉落协议通知时,配置上不触发后续处理", new ReadOnlySpan<(string, object)>(in reference));
				return;
			}
		}
		List<RewardItemData> list = new List<RewardItemData>();
		List<RewardItemData> list2 = new List<RewardItemData>();
		List<RewardItemData> list3 = new List<RewardItemData>();
		int soarStrengthItemCount = 0;
		foreach (int item3 in keys)
		{
			RewardItemInfoList val2 = rewardItems[item3];
			RepeatedField<RewardItemInfo> val3 = ((val2 != null) ? val2.ItemList : null);
			if (val3 == null || val3.Count == 0)
			{
				continue;
			}
			int dropItemType = int.Parse(item3.ToString());
			foreach (RewardItemInfo item4 in val3)
			{
				InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(item4.ItemId);
				RewardItemData item = new RewardItemData(item4.ItemId, item4.Count, item4.IncrId, (EDropItemType)dropItemType, isDailyActivityReward);
				if (item4.ItemId == SoarStrengthItemId)
				{
					soarStrengthItemCount += item4.Count;
				}
				switch (itemDataTypeByConfigId)
				{
				case InventoryDefine.EItemDataType.RoleSkinItem:
					list2.Add(item);
					break;
				case InventoryDefine.EItemDataType.FlySkinItem:
				{
					FlySkinConfig value2 = ConfigFlySkinConfigById.GetConfig(item4.ItemId, true).Value;
					if (value2.IsSpecialViewAfterObtain)
					{
						list3.Add(item);
					}
					else
					{
						list.Add(item);
					}
					break;
				}
				default:
					list.Add(item);
					break;
				}
			}
		}
		ApplyDailyActivityLivenessUnionExpSplitForDisplay(reason, notify, list);
		if (Array.IndexOf(ItemRewardDefine.FillRoleDevelopStateTagReasonIdList, reason) >= 0)
		{
			ItemRewardRoleDevelopStateTagUtil.FillRewardRoleDevelopStateTagType(list);
		}
		ItemRewardModel instance2 = ItemRewardModel.Instance;
		Log.Instance.Info((ELogModule)86, (ELogAuthor)38, "[ItemRewardController]当掉落协议通知时", new ReadOnlySpan<(string, object)>(("reasonId", (object)reason)));
		if (instance2.CurrentReasonId != reason)
		{
			instance2.ClearCurrentRewardData();
		}
		instance2.CurrentReasonId = reason;
		if (Array.IndexOf(ItemRewardDefine.BlockReasonIdList, reason) >= 0)
		{
			return;
		}
		switch (reason)
		{
		case 20200:
			OpenExploreLevelRewardView(list.ToArray());
			return;
		case 52401:
			OpenEncircleRewardView(list);
			return;
		case 19707:
			RoguelikeModel.Instance.ShowRewardList = list;
			KuroSdkReport.Instance.OnRougeFinish();
			return;
		case 15008:
		{
			List<IRewardExploreConfirmButton> list4 = new List<IRewardExploreConfirmButton>();
			RewardExploreConfirmButtonData item2 = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "ConfirmBox_45_ButtonText_1",
				DescriptionTextId = null,
				DescriptionArgs = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = false,
				OnClickedCallback = (int num4) =>
				{
					if (UiManager.Instance.IsViewShow(EUiViewName.ExploreRewardView))
					{
						UiManager.Instance.CloseView(EUiViewName.ExploreRewardView);
					}
				}
			};
			list4.Add(item2);
			string tip = null;
			if (notify.Magnification > 1)
			{
				DoubleDropFrom val4 = notify.From;
				if ((int)val4 != 1)
				{
					if ((int)val4 == 2)
					{
						int lastUnGetRewardLevelPlayId = ActivityRegressModel.Instance.LastUnGetRewardLevelPlayId;
						if (lastUnGetRewardLevelPlayId != 0)
						{
							ActivityRegressModel.Instance.LastUnGetRewardLevelPlayId = 0;
							var (flag, num, num2, key, key2) = ActivityRegressModel.Instance.GetLevelPlayDoubleDropTuple(lastUnGetRewardLevelPlayId);
							if (flag)
							{
								string multiText = TextConfig.Instance.GetMultiText(key2);
								string multiText2 = TextConfig.Instance.GetMultiText(key, num.ToString(), num2.ToString());
								tip = multiText + multiText2;
							}
						}
					}
				}
				else
				{
					ActivityDoubleRewardController instance3 = ActivityDoubleRewardController.Instance;
					int num3 = 1;
					List<int> list5 = new List<int>(num3);
					CollectionsMarshal.SetCount(list5, num3);
					Span<int> span = CollectionsMarshal.AsSpan(list5);
					int index = 0;
					span[index] = 3;
					tip = instance3.GetDungeonUpActivityFullTip(list5, isInstance: false);
				}
			}
			OpenExploreRewardView(3006, isSuccess: true, list, null, null, list4, null, null, null, tip, null, null, null, null, true);
			return;
		}
		case 6003:
			if (val.HasValue)
			{
				value = val.Value;
				OpenQuestRewardView(value.RewardViewId, list);
				return;
			}
			break;
		}
		if (val.HasValue)
		{
			if (list2.Count > 0)
			{
				SkinController.Instance.OpenObtainSkinView(list2.ToArray(), list.ToArray());
				return;
			}
			if (list3.Count > 0)
			{
				SkinController.Instance.OpenObtainFlySkinView(list3.ToArray(), list.ToArray());
				return;
			}
			value = val.Value;
			int rewardViewId = value.RewardViewId;
			if (soarStrengthItemCount > 0)
			{
				OpenCommonRewardView(rewardViewId, list, () =>
				{
					OpenSoarStrengthUpView(soarStrengthItemCount);
				});
			}
			else
			{
				OpenCommonRewardView(rewardViewId, list);
			}
		}
		else
		{
			AddItemList(list);
		}
	}

	private void OnMsgItemObtainNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ItemObtainNotify notify = (ItemObtainNotify)msg;
		OnItemObtainNotify(notify, null);
	}

	public void OnItemObtainNotify(ItemObtainNotify notify, Action<bool?>? callback)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<RewardItemPackage> rewardItemPackages = notify.RewardItemPackages;
		if (rewardItemPackages.Count <= 0 || TryShowConsoleExtraPayGiftPreview(notify.Reason, () =>
		{
			OnItemObtainNotify(notify, callback);
		}))
		{
			return;
		}
		List<RewardItemData> list = new List<RewardItemData>();
		List<RewardItemData> list2 = new List<RewardItemData>();
		List<RewardItemData> list3 = new List<RewardItemData>();
		List<RewardItemData> list4 = new List<RewardItemData>();
		List<RewardItemData> list5 = new List<RewardItemData>();
		List<RewardItemData> list6 = new List<RewardItemData>();
		List<RewardItemPackage> list7 = new List<RewardItemPackage>();
		int num = 0;
		foreach (RewardItemPackage item7 in rewardItemPackages)
		{
			switch (InventoryConfig.Instance.GetItemDataTypeByConfigId(item7.RewardItem.Id))
			{
			case InventoryDefine.EItemDataType.RoleItem:
				list7.Add(item7);
				break;
			case InventoryDefine.EItemDataType.RoleSkinItem:
			{
				RewardItemData item2 = new RewardItemData(item7.RewardItem.Id, item7.RewardItem.Count, item7.RewardItem.IncrId);
				list2.Add(item2);
				break;
			}
			case InventoryDefine.EItemDataType.FlySkinItem:
			{
				RewardItemData item6 = new RewardItemData(item7.RewardItem.Id, item7.RewardItem.Count, item7.RewardItem.IncrId);
				FlySkinConfig value = ConfigFlySkinConfigById.GetConfig(item7.RewardItem.Id, true).Value;
				if (value.IsSpecialViewAfterObtain)
				{
					list3.Add(item6);
				}
				else
				{
					list.Add(item6);
				}
				break;
			}
			case InventoryDefine.EItemDataType.MotorStickerItem:
			case InventoryDefine.EItemDataType.MotorFrameItem:
			case InventoryDefine.EItemDataType.MotorDecorationItem:
			case InventoryDefine.EItemDataType.MotorSkinItem:
			{
				RewardItemData item5 = new RewardItemData(item7.RewardItem.Id, item7.RewardItem.Count, item7.RewardItem.IncrId);
				list4.Add(item5);
				list.Add(item5);
				break;
			}
			case InventoryDefine.EItemDataType.OrnamentItem:
			{
				RewardItemData item4 = new RewardItemData(item7.RewardItem.Id, item7.RewardItem.Count, item7.RewardItem.IncrId);
				list5.Add(item4);
				list.Add(item4);
				break;
			}
			case InventoryDefine.EItemDataType.MechaPartItem:
			case InventoryDefine.EItemDataType.MechaDyeColorItem:
			case InventoryDefine.EItemDataType.MechaChromaItem:
			{
				RewardItemData item3 = new RewardItemData(item7.RewardItem.Id, item7.RewardItem.Count, item7.RewardItem.IncrId);
				list6.Add(item3);
				list.Add(item3);
				break;
			}
			default:
			{
				RewardItemData item = new RewardItemData(item7.RewardItem.Id, item7.RewardItem.Count, item7.RewardItem.IncrId);
				if (item7.RewardItem.Id == SoarStrengthItemId)
				{
					num += item7.RewardItem.Count;
				}
				list.Add(item);
				break;
			}
			}
		}
		int reason = notify.Reason;
		ApplyDailyActivityLivenessUnionExpSplitForDisplay(reason, null, list);
		Log.Instance.Info((ELogModule)86, (ELogAuthor)38, "[ItemRewardController]当服务端通知奖励获得时", new ReadOnlySpan<(string, object)>(("reasonId", (object)reason)));
		DispatchPackagedReward(reason, list, list7, list2, list3, list4, list5, list6, num, callback, notify);
	}

	public void DispatchPackagedReward(int reasonId, List<RewardItemData> rewardItemDataList, List<RewardItemPackage> characterItemList, List<RewardItemData> obtainSkinItemDataList, List<RewardItemData> obtainFlySkinItemDataList, List<RewardItemData> obtainMotorItemDataList, List<RewardItemData> obtainOrnamentItemDataList, List<RewardItemData> obtainMechaItemDataList, int soarStrengthItemCount, Action<bool?>? callback = null, ItemObtainNotify? originNotify = null)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		if (Array.IndexOf(ItemRewardDefine.BlockObtainReasonIdList, reasonId) >= 0)
		{
			return;
		}
		bool flag = false;
		foreach (RewardItemData rewardItemData in rewardItemDataList)
		{
			if (rewardItemData.ConfigId == 50021)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		ItemRewardModel instance = ItemRewardModel.Instance;
		if (instance.CurrentReasonId != reasonId)
		{
			instance.ClearCurrentRewardData();
		}
		instance.CurrentReasonId = reasonId;
		Nullable val = ((Array.IndexOf(GetRewardViewReasonArray(), reasonId) >= 0) ? ItemRewardConfig.Instance.GetRewardViewFromSourceConfig(reasonId) : ((Nullable)null));
		if (val.HasValue)
		{
			RewardViewFromSource value = val.Value;
			int rewardViewId = value.RewardViewId;
			value = val.Value;
			int rewardSourceId = value.RewardSourceId;
			if (rewardSourceId == 13000 && !ItemExchangeController.Instance.NeedPop)
			{
				return;
			}
			switch (rewardSourceId)
			{
			case 6003:
				OpenQuestRewardView(rewardViewId, rewardItemDataList, () =>
				{
					callback?.Invoke(null);
				});
				return;
			case 27002:
				ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_AutoMaterial");
				return;
			}
			if (soarStrengthItemCount > 0)
			{
				OpenObtainItemNormalRewardView(reasonId, rewardViewId, rewardItemDataList, () =>
				{
					OpenSoarStrengthUpView(soarStrengthItemCount);
				});
				return;
			}
			if ((rewardSourceId == 18500 || rewardSourceId == 18504 || rewardSourceId == 18505) && BattlePassController.Instance.IsNeedExtraRewardView())
			{
				OpenBattlePassExtraRewardView(rewardItemDataList);
				return;
			}
			if (rewardSourceId == 48007 && !ActivityRegressModel.Instance.ActivityData.IsPayRewardUnlock() && ActivityRegressController.Instance.IsNeedExtraRewardView())
			{
				OpenRegressBpRewardView(rewardItemDataList);
				return;
			}
			if (reasonId == 53101)
			{
				OpenCommonRewardView(rewardViewId, rewardItemDataList, () =>
				{
					if (UiManager.Instance.GetViewByName(EUiViewName.TetrisPlayView) is TetrisPlayView tetrisPlayView)
					{
						tetrisPlayView.TetrisRewardClose();
					}
				});
				return;
			}
			if (obtainMotorItemDataList.Count > 0 && reasonId == 8001)
			{
				OpenMotorItemRewardView(rewardViewId, rewardItemDataList, obtainMotorItemDataList);
				return;
			}
			if (characterItemList.Count == 0 && obtainSkinItemDataList.Count == 0 && obtainFlySkinItemDataList.Count == 0 && obtainOrnamentItemDataList.Count == 0 && obtainMechaItemDataList.Count == 0)
			{
				OpenObtainItemNormalRewardView(reasonId, rewardViewId, rewardItemDataList, () =>
				{
					callback?.Invoke(null);
				});
				return;
			}
			if (rewardItemDataList.Count == 0 && characterItemList.Count > 0)
			{
				foreach (RewardItemPackage characterItem in characterItemList)
				{
					GachaController.Instance.CommonShowRoleResult(characterItem, skipOpenAnime: true, hideExtraReward: false);
				}
				return;
			}
			if (obtainSkinItemDataList.Count > 0)
			{
				SkinController.Instance.OpenObtainSkinView(obtainSkinItemDataList.ToArray(), rewardItemDataList.ToArray());
				return;
			}
			if (obtainFlySkinItemDataList.Count > 0)
			{
				SkinController.Instance.OpenObtainFlySkinView(obtainFlySkinItemDataList.ToArray(), rewardItemDataList.ToArray());
				return;
			}
			if (obtainOrnamentItemDataList.Count > 0)
			{
				OpenOrnamentItemRewardView(rewardViewId, rewardItemDataList, obtainOrnamentItemDataList, () =>
				{
					callback?.Invoke(null);
				});
				return;
			}
			if (obtainMechaItemDataList.Count > 0 && reasonId == 8001)
			{
				if (!OpenMechaItemRewardView(rewardViewId, rewardItemDataList, obtainMechaItemDataList, onCloseCallback))
				{
					OpenObtainItemNormalRewardView(reasonId, rewardViewId, rewardItemDataList, onCloseCallback);
				}
				return;
			}
			OpenObtainItemNormalRewardView(reasonId, rewardViewId, rewardItemDataList, () =>
			{
				foreach (RewardItemPackage characterItem2 in characterItemList)
				{
					GachaController.Instance.CommonShowRoleResult(characterItem2, skipOpenAnime: true, hideExtraReward: false);
				}
				callback?.Invoke(null);
			});
		}
		else if (reasonId > 50000)
		{
			int? intConfig = ConfigCommonParamById.GetIntConfig("DefaultConfigId");
			if (intConfig.HasValue)
			{
				OpenObtainItemNormalRewardView(reasonId, intConfig.Value, rewardItemDataList, () =>
				{
					callback?.Invoke(null);
				});
			}
		}
		else
		{
			AddItemList(rewardItemDataList);
			if (callback != null)
			{
				Log.Instance.Error((ELogModule)63, (ELogAuthor)8, "OnItemObtainNotify err", new ReadOnlySpan<(string, object)>(("notify", (object)originNotify)));
			}
		}
		void onCloseCallback()
		{
			foreach (RewardItemPackage characterItem3 in characterItemList)
			{
				GachaController.Instance.CommonShowRoleResult(characterItem3, skipOpenAnime: true, hideExtraReward: false);
			}
			callback?.Invoke(null);
		}
	}

	private void OpenObtainItemNormalRewardView(int reasonId, int configId, List<RewardItemData>? rewardItemDataList = null, Action? onCloseCallback = null)
	{
		if (reasonId == 8001)
		{
			OpenPayRewardView(configId, rewardItemDataList, onCloseCallback);
		}
		else
		{
			OpenCommonRewardView(configId, rewardItemDataList, onCloseCallback);
		}
	}

	public void OpenCommonRewardView(int configId, List<RewardItemData>? rewardItemDataList = null, Action? onCloseCallback = null)
	{
		RewardData<ICommonRewardInfo> rewardData = ItemRewardModel.Instance.RefreshCommonRewardDataFromConfig(configId, EUiViewName.CommonRewardView, rewardItemDataList, onCloseCallback);
		if (rewardData != null)
		{
			Open(rewardData);
		}
	}

	public void OpenPayRewardView(int configId, List<RewardItemData>? rewardItemDataList = null, Action? onCloseCallback = null)
	{
		RewardData<ICommonRewardInfo> rewardData = ItemRewardModel.Instance.CreateCommonRewardDataFromConfig(configId, EUiViewName.PayRewardView, rewardItemDataList, onCloseCallback);
		if (rewardData != null)
		{
			ItemRewardModel.Instance.CacheCommonRewardDataList.Add(rewardData);
			if (GameModeModel.Instance.WorldDone)
			{
				Open(rewardData);
			}
		}
	}

	public bool OpenMechaItemRewardView(int configId, List<RewardItemData> rewardItemDataList, List<RewardItemData> obtainMechaItemDataList, Action? onCloseCallback = null)
	{
		MechaSkinBuyDetailView mechaSkinBuyDetailView = UiManager.Instance.GetViewByName(EUiViewName.MechaSkinBuyDetailView) as MechaSkinBuyDetailView;
		if (obtainMechaItemDataList.Count == 0 || !FunctionModel.Instance.IsOpen(EFunctionType.MechaDevelop) || mechaSkinBuyDetailView == null || !mechaSkinBuyDetailView.TryGetRewardMechaModelId(obtainMechaItemDataList, out var modelId))
		{
			return false;
		}
		RewardData<ICommonRewardInfo> rewardData = ItemRewardModel.Instance.RefreshCommonRewardDataFromConfig(configId, EUiViewName.CommonRewardView, rewardItemDataList, onCloseCallback, "MotorBike_Shop_CloseButton", "OrnamentShop_text_01", null, goDiyCallback, tipsCanSkip: false);
		if (rewardData == null)
		{
			return false;
		}
		Open(rewardData);
		return true;
		void goDiyCallback()
		{
			if (GameModeModel.Instance.WorldDone && FunctionModel.Instance.IsOpen(EFunctionType.MechaDevelop) && MechaSystemModel.Instance.GetDiyData().IsModelOwned(modelId))
			{
				MechaRootViewModel mechaRootViewModel = new MechaRootViewModel();
				mechaRootViewModel.Init(modelId, EUiTabViewName.MechaDiyTabView);
				UiManager.Instance.OpenView(EUiViewName.MechaRootView, mechaRootViewModel);
			}
		}
	}

	public void OpenQuestRewardView(int configId, List<RewardItemData>? rewardItemDataList = null, Action? onCloseCallback = null)
	{
		RewardData<ICommonRewardInfo> rewardData = ItemRewardModel.Instance.RefreshCommonRewardDataFromConfig(configId, EUiViewName.QuestRewardView, rewardItemDataList, onCloseCallback);
		if (rewardData != null)
		{
			Open(rewardData);
		}
	}

	private bool TryShowConsoleExtraPayGiftPreview(int reasonId, Action onConfirm)
	{
		PayShopModel instance = PayShopModel.Instance;
		if (instance == null)
		{
			return false;
		}
		PayGiftPreviewBuildResult payGiftPreviewBuildResult = instance.TryBuildConsoleExtraPayGiftPreview(reasonId);
		if (payGiftPreviewBuildResult == null)
		{
			return false;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("DefaultConfigId");
		if (!intConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)28, "[ConsoleExtraPayGift] DefaultConfigId missing, fallback to normal flow", default(ReadOnlySpan<(string, object)>));
			instance.ClearPreviewPayGiftEntries();
			return false;
		}
		RewardData<ICommonRewardInfo> rewardData = ItemRewardModel.Instance.RefreshCommonRewardDataFromConfig(intConfig.Value, EUiViewName.CommonRewardView, payGiftPreviewBuildResult.PreviewItems, previewOnClose, null, "PayGiftUseConfirm", null, null, tipsCanSkip: true, disableMaskClose: true);
		if (rewardData == null)
		{
			instance.ClearPreviewPayGiftEntries();
			return false;
		}
		Open(rewardData);
		return true;
		void previewOnClose()
		{
			PayShopModel.Instance?.ClearPreviewPayGiftEntries();
			onConfirm();
		}
	}

	public void OpenExploreLevelRewardView(RewardItemData[]? rewardItemDataList = null)
	{
		CountryExploreLevelData currentCountryExploreLevelData = ExploreLevelModel.Instance.GetCurrentCountryExploreLevelData();
		if (currentCountryExploreLevelData != null)
		{
			int exploreLevel = currentCountryExploreLevelData.GetExploreLevel();
			ExploreRewardQueue.Push((rewardItemDataList ?? Array.Empty<RewardItemData>(), exploreLevel));
			if (ExploreRewardQueue.Size == 1)
			{
				OpenExploreLevelRewardViewFromQueue();
			}
		}
	}

	private void OnExploreLevelRewardViewShowEnd()
	{
		ExploreRewardQueue.Pop();
		OpenExploreLevelRewardViewFromQueue();
	}

	private void OpenExploreLevelRewardViewFromQueue()
	{
		if (!ExploreRewardQueue.Empty)
		{
			(RewardItemData[], int) front = ExploreRewardQueue.Front;
			RewardItemData[] item = front.Item1;
			int item2 = front.Item2;
			RewardData<IExploreLevelRewardInfo> exploreLevelRewardData = ItemRewardModel.Instance.GetExploreLevelRewardData(EUiViewName.ExploreLevelRewardView, item2, item2 + 1, new List<RewardItemData>(item));
			Open(exploreLevelRewardData);
		}
	}

	public void OpenCompositeRewardView(int configId, bool isSuccess = true, List<RewardItemData>? rewardItemDataList = null, List<IRewardProgress>? progressQueue = null)
	{
		RewardData<ICompositeRewardInfo> rewardData = ItemRewardModel.Instance.RefreshCompositeRewardDataFromConfig(configId, isSuccess, rewardItemDataList, progressQueue);
		if (rewardData != null)
		{
			Open(rewardData);
		}
	}

	public bool OpenExploreRewardView(int configId, bool isSuccess = true, List<RewardItemData>? rewardItemDataList = null, IRewardExploreRecord? exploreRecordInfo = null, List<IRewardExploreBar>? exploreBarDataList = null, List<IRewardExploreConfirmButton>? buttonInfoList = null, List<IRewardExploreTargetReached>? targetReached = null, IRewardExploreToggle? stateToggle = null, Action? onCloseCallback = null, string? tip = null, Action<bool>? finishCallback = null, bool? isShowOnlineChallengePlayer = null, List<IRewardExploreFriendData>? exploreFriendDataList = null, ReachTargetData? scoreReachedData = null, bool? isRewardMultiLine = null, AccumulatedScoreData? accumulatedScoreData = null, string? titleTextId = null)
	{
		RewardData<IExploreRewardInfo> rewardData = ItemRewardModel.Instance.RefreshExploreRewardDataFromConfig(configId, isSuccess, rewardItemDataList, exploreRecordInfo, exploreBarDataList, buttonInfoList, targetReached, stateToggle, onCloseCallback, tip, isShowOnlineChallengePlayer, exploreFriendDataList, scoreReachedData, isRewardMultiLine, accumulatedScoreData, titleTextId);
		if (rewardData == null)
		{
			return false;
		}
		Open(rewardData, finishCallback);
		return true;
	}

	public bool OpenExploreRewardViewNew(IExploreRewardViewData data)
	{
		RewardData<IExploreRewardInfo> rewardData = ItemRewardModel.Instance.RefreshExploreRewardDataFromConfigNew(data);
		if (rewardData == null)
		{
			return false;
		}
		Open(rewardData, data.FinishCallback);
		return true;
	}

	public bool OpenBattlePassExtraRewardView(List<RewardItemData> rewardItemDataList)
	{
		RewardData<IBattlePassExtraRewardInfo> rewardData = BattlePassController.Instance.BuildExtraRewardData(rewardItemDataList);
		Open(rewardData, rewardData.GetRewardInfo().FinishCallback);
		return true;
	}

	public bool OpenRegressBpRewardView(List<RewardItemData> rewardItemDataList)
	{
		RewardData<IBattlePassExtraRewardInfo> rewardData = ActivityRegressController.Instance.BuildExtraRewardData(rewardItemDataList);
		Open(rewardData, rewardData.GetRewardInfo().FinishCallback);
		return true;
	}

	public bool OpenEncircleRewardView(List<RewardItemData> rewardItemDataList)
	{
		RewardData<IEncircleRewardInfo> rewardData = ActivityEncircleController.Instance.BuildRewardData(rewardItemDataList);
		Open(rewardData);
		return true;
	}

	public bool OpenMotorItemRewardView(int configId, List<RewardItemData> rewardItemDataList, List<RewardItemData> obtainMotorItemDataList)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		bool flag = FunctionModel.Instance.IsOpen(EFunctionType.MotorDevelop);
		bool flag2 = false;
		if (flag)
		{
			flag2 = MotorcycleDiyModel.Instance.IsEquipDefaultSkin();
		}
		bool flag3 = flag & flag2;
		string leftBtnTextId = (flag ? "MotorBike_Shop_CloseButton" : null);
		string rightBtnTextId = (flag3 ? "MotorBike_Shop_EquipButton" : null);
		int jumpDiyType = 0;
		if (UiManager.Instance.IsViewOpen(EUiViewName.MotorSkinBuyDetailView))
		{
			MotorSkinBuyDetailViewData motorSkinBuyDetailViewData = (UiManager.Instance.GetViewByName(EUiViewName.MotorSkinBuyDetailView) as MotorSkinBuyDetailView)?.GetViewData();
			if (motorSkinBuyDetailViewData != null)
			{
				Nullable val = (motorSkinBuyDetailViewData.GetCurrentGoodsData()?.GetMotorSkinData())?.GetMotorSkinShow();
				if (val.HasValue)
				{
					MotorSkinShow value = val.Value;
					jumpDiyType = value.JumpDiyRoot;
				}
			}
		}
		Action rightAction = (flag3 ? ((Action)(() =>
		{
			MotorcycleDiyController.Instance.OpenTargetViewByReward(new List<RewardItemData>(obtainMotorItemDataList), jumpDiyType);
		})) : null);
		RewardData<ICommonRewardInfo> rewardData = ItemRewardModel.Instance.RefreshCommonRewardDataFromConfig(configId, EUiViewName.CommonRewardView, rewardItemDataList, null, leftBtnTextId, rightBtnTextId, quitCallback, rightAction, tipsCanSkip: false);
		if (rewardData == null)
		{
			return false;
		}
		Open(rewardData);
		return true;
		static void quitCallback()
		{
			if (MotorcycleDiyModel.Instance.IsEquipFrameLockedByPlayer())
			{
				MotorcycleDiyModel.Instance.ResetSelectedItemInfo();
			}
		}
	}

	public bool OpenOrnamentItemRewardView(int configId, List<RewardItemData> rewardItemDataList, List<RewardItemData> obtainOrnamentItemDataList, Action? onCloseCallback = null)
	{
		RewardData<ICommonRewardInfo> rewardData = ItemRewardModel.Instance.RefreshCommonRewardDataFromConfig(configId, EUiViewName.CommonRewardView, rewardItemDataList, null, "MotorBike_Shop_CloseButton", "OrnamentShop_text_01", quitCallback, equipCallback, tipsCanSkip: false);
		if (rewardData == null)
		{
			return false;
		}
		Open(rewardData);
		return true;
		void equipCallback()
		{
			if (obtainOrnamentItemDataList != null && obtainOrnamentItemDataList.Count > 0)
			{
				int configId2 = obtainOrnamentItemDataList[0].ConfigId;
				RoleController.Instance.SkipToRoleOrnamentViewByItemId(configId2);
			}
			onCloseCallback?.Invoke();
		}
		void quitCallback()
		{
			onCloseCallback?.Invoke();
		}
	}

	public void Open<T>(RewardData<T> rewardData, Action<bool>? finishCallback = null) where T : IRewardInfo
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.DrawMainView))
		{
			return;
		}
		T rewardInfo = rewardData.GetRewardInfo();
		if (UiManager.Instance.IsViewOpen(rewardInfo.ViewName))
		{
			EventSystem.Instance.Emit(EEventName.OnRefreshRewardView, (IRewardDataInterface)rewardData);
			return;
		}
		EUiViewName viewName = rewardInfo.ViewName;
		UiManager.Instance.OpenView(viewName, rewardData, (bool success, int viewId) =>
		{
			finishCallback?.Invoke(success);
			if (success)
			{
				UiModel.Instance.NormalStack.Peek()?.AddChildViewById(viewId);
			}
		});
	}

	public void Close(RewardData<IRewardInfo>? rewardData = null)
	{
		if (rewardData != null)
		{
			EUiViewName viewName = rewardData.GetRewardInfo().ViewName;
			if (UiManager.Instance.IsViewShow(viewName))
			{
				UiManager.Instance.CloseView(viewName);
			}
			return;
		}
		if (UiManager.Instance.IsViewShow(EUiViewName.CommonRewardView))
		{
			UiManager.Instance.CloseView(EUiViewName.CommonRewardView);
		}
		if (UiManager.Instance.IsViewShow(EUiViewName.CompositeRewardView))
		{
			UiManager.Instance.CloseView(EUiViewName.CompositeRewardView);
		}
		if (UiManager.Instance.IsViewShow(EUiViewName.ExploreRewardView))
		{
			UiManager.Instance.CloseView(EUiViewName.ExploreRewardView);
		}
	}

	public void SetItemList(List<RewardItemData> rewardItemList)
	{
		ItemRewardModel.Instance.SetItemList(rewardItemList);
	}

	public void AddItemList(List<RewardItemData> rewardItemList)
	{
		ItemRewardModel.Instance.AddItemList(rewardItemList);
	}

	public void SetProgressQueue(List<IRewardProgress> progressQueue)
	{
		ItemRewardModel.Instance.SetProgressQueue(progressQueue);
	}

	public void SetExploreBarDataList(List<IRewardExploreBar> exploreBarDataList)
	{
		ItemRewardModel.Instance.SetExploreBarDataList(exploreBarDataList);
	}

	public void SetExploreRecordInfo(IRewardExploreRecord exploreRecordInfo)
	{
		ItemRewardModel.Instance.SetExploreRecordInfo(exploreRecordInfo);
	}

	public void SetButtonList(List<IRewardExploreConfirmButton> exploreButtonInfo)
	{
		ItemRewardModel.Instance.SetButtonList(exploreButtonInfo);
	}

	public void SetExploreFriendDataList(List<IRewardExploreFriendData> exploreFriendDataList)
	{
		ItemRewardModel.Instance.SetExploreFriendDataList(exploreFriendDataList);
	}

	public List<IRewardExploreFriendData> BuildExploreFriendDataList()
	{
		List<IRewardExploreFriendData> list = new List<IRewardExploreFriendData>();
		FriendModel instance = FriendModel.Instance;
		OnlineModel instance2 = OnlineModel.Instance;
		foreach (OnlineTeamData team in instance2.GetTeamList())
		{
			if (!team.IsSelf)
			{
				int playerId = team.PlayerId;
				OnlineTeamData currentTeamListById = instance2.GetCurrentTeamListById(playerId);
				string playerIconPath = ((currentTeamListById != null) ? PersonalModel.Instance.GetPlayerHeadData(team.HeadId, needLog: false).GetRoleHeadIconCircle() : "");
				string playerIndexPath = ((currentTeamListById != null) ? BuildTeamIndexIcon(currentTeamListById.PlayerNumber) : "");
				RewardExploreFriendData item = new RewardExploreFriendData
				{
					PlayerId = playerId,
					PlayerLevel = team.Level,
					IsMyFriend = instance.IsMyFriend(playerId),
					PlayerName = (currentTeamListById?.PlayerName ?? ""),
					PlayerDesc = (currentTeamListById?.Signature ?? ""),
					PlayerIconPath = playerIconPath,
					PlayerIndexPath = playerIndexPath,
					OnClickCallback = (int pid) =>
					{
						FriendController.Instance.RequestFriendApplyAddSend(pid, (FriendApplyWay)1);
					}
				};
				list.Add(item);
			}
		}
		return list;
	}

	private string BuildTeamIndexIcon(int onlineIndex)
	{
		string resourceId = $"FormationOnline{onlineIndex}PIcon";
		return UiResourceConfig.Instance.GetResourcePath(resourceId);
	}

	public List<int> BuildExploreFriendIdList()
	{
		List<int> list = new List<int>();
		foreach (OnlineTeamData team in OnlineModel.Instance.GetTeamList())
		{
			if (!team.IsSelf)
			{
				list.Add(team.PlayerId);
			}
		}
		return list;
	}

	public void PlayAudio(string? audioId, PlayResult? result = null)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!StringUtils.IsEmpty(audioId))
		{
			Nullable audioPath = AudioConfig.Instance.GetAudioPath(audioId);
			if (audioPath.HasValue)
			{
				AudioController instance = AudioController.Instance;
				Audio value = audioPath.Value;
				instance.PostEventByUi(value.Path, result, (int?)null, (FOnAkPostEventCallback)null);
			}
		}
	}

	public void OpenSoarStrengthUpView(int strengthItemCount)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		int? intConfig = ConfigCommonParamById.GetIntConfig("FlyStrengthItemId");
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(intConfig.Value);
		if (!itemConfig.HasValue)
		{
			return;
		}
		ItemInfo value = itemConfig.Value;
		if (value.ParametersLength == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		value = itemConfig.Value;
		if (num2 < value.ParametersLength)
		{
			value = itemConfig.Value;
			DicIntInt value2 = value.Parameters(num2).Value;
			num = value2.Value;
		}
		if (num == 0)
		{
			return;
		}
		Nullable config = ConfigPropRewardConfById.GetConfig(num, true);
		if (!config.HasValue)
		{
			return;
		}
		float num3 = 0f;
		int num4 = 0;
		while (true)
		{
			int num5 = num4;
			PropRewardConf value3 = config.Value;
			if (num5 >= value3.PropsLength)
			{
				break;
			}
			value3 = config.Value;
			ConfigPropValue value4 = value3.Props(num4).Value;
			if (value4.Id == 10)
			{
				num3 = value4.Value;
				break;
			}
			num4++;
		}
		if (num3 != 0f)
		{
			num3 *= (float)strengthItemCount;
			int num6 = (int)FormationAttributeController.Instance.GetMax(EFormationAttributeId.SoarStrength);
			FormationProperty value5 = ConfigFormationPropertyById.GetConfig(10, true).Value;
			AttributeInfo attributeInfo = new AttributeInfo
			{
				Name = value5.Name,
				IconPath = value5.Icon,
				ShowArrow = true,
				PreText = ((int)Math.Floor((double)((float)num6 - num3) / 100.0)).ToString(),
				CurText = ((int)Math.Floor((double)num6 / 100.0)).ToString()
			};
			LevelUpSuccessAttributeData levelUpSuccessAttributeData = new LevelUpSuccessAttributeData
			{
				Title = "Flying_EnergyUp",
				StrengthUpgradeData = new StrengthUpgradeData
				{
					AttributeId = EFormationAttributeId.SoarStrength,
					SingleStrengthValue = ConfigCommonParamById.GetIntConfig("FlySingleStrengthValue").Value,
					MaxSingleStrengthItemCount = ConfigCommonParamById.GetIntConfig("FlyMaxSingleStrengthItemCount").Value,
					MaxStrength = num6
				}
			};
			int num7 = 1;
			List<IAttributeInfo> list = new List<IAttributeInfo>(num7);
			CollectionsMarshal.SetCount(list, num7);
			Span<IAttributeInfo> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = attributeInfo;
			levelUpSuccessAttributeData.AttributeInfo = list;
			LevelUpSuccessAttributeData data = levelUpSuccessAttributeData;
			RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(data);
		}
	}

	public static ItemRewardController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ItemRewardController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemRewardController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
