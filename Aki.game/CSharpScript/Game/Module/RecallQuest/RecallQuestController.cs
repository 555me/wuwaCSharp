using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.QuestNew.Controller;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.Module.RecallQuest;

[Controller(0)]
public class RecallQuestController : UiControllerBase
{
	private bool IsTrackSlotAttached;

	private static RecallQuestController? _Instance;

	public static RecallQuestController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		base.OnRegisterNetEvent();
		Net.Instance.Register((ENotifyMessageId)22473, (Action<IMessage, CallbackStatus>)OnRecallQuestListNotify);
		Net.Instance.Register((ENotifyMessageId)21520, (Action<IMessage, CallbackStatus>)OnRecallQuestStatusUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)17631, (Action<IMessage, CallbackStatus>)OnRecallQuestFinishListNotify);
		Net.Instance.Register((ENotifyMessageId)22519, (Action<IMessage, CallbackStatus>)OnDestroyRecallQuestsNotify);
		Net.Instance.Register((ENotifyMessageId)23747, (Action<IMessage, CallbackStatus>)OnLeaveQuestRecallNotify);
		Net.Instance.Register((ENotifyMessageId)28194, (Action<IMessage, CallbackStatus>)OnRecallInfoNotify);
		Net.Instance.Register((ENotifyMessageId)24022, (Action<IMessage, CallbackStatus>)OnPlayerRecallInfoNotify);
		Net.Instance.Register((ENotifyMessageId)18350, (Action<IMessage, CallbackStatus>)OnRecallQuestGiveUpNotify);
		Net.Instance.Register((ENotifyMessageId)21037, (Action<IMessage, CallbackStatus>)OnTraceRecallQuestNotify);
		Net.Instance.Register((ENotifyMessageId)20360, (Action<IMessage, CallbackStatus>)OnRecallInstSaveDataNotify);
		Net.Instance.Register((ENotifyMessageId)21677, (Action<IMessage, CallbackStatus>)OnRecallItemBagDeltaNotify);
		Net.Instance.Register((ENotifyMessageId)23519, (Action<IMessage, CallbackStatus>)OnRecallItemBagObtainNotify);
		Net.Instance.Register((ENotifyMessageId)29489, (Action<IMessage, CallbackStatus>)OnRecallItemBagRemoveNotify);
		Net.Instance.Register((ENotifyMessageId)24918, (Action<IMessage, CallbackStatus>)ItemHintController.Instance.HandleRecallItemRewardNotify);
		Net.Instance.Register((ENotifyMessageId)25160, (Action<IMessage, CallbackStatus>)OnRecallExploreSkillRouletteNotify);
		Net.Instance.Register((ENotifyMessageId)18288, (Action<IMessage, CallbackStatus>)OnRecallMapMarkInfoNotify);
		Net.Instance.Register((ENotifyMessageId)28295, (Action<IMessage, CallbackStatus>)OnRecallMapMarkUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		base.OnUnRegisterNetEvent();
		Net.Instance.UnRegister((ENotifyMessageId)22473);
		Net.Instance.UnRegister((ENotifyMessageId)21037);
		Net.Instance.UnRegister((ENotifyMessageId)21520);
		Net.Instance.UnRegister((ENotifyMessageId)17631);
		Net.Instance.UnRegister((ENotifyMessageId)22519);
		Net.Instance.UnRegister((ENotifyMessageId)23747);
		Net.Instance.UnRegister((ENotifyMessageId)28194);
		Net.Instance.UnRegister((ENotifyMessageId)24022);
		Net.Instance.UnRegister((ENotifyMessageId)18350);
		Net.Instance.UnRegister((ENotifyMessageId)20360);
		Net.Instance.UnRegister((ENotifyMessageId)21677);
		Net.Instance.UnRegister((ENotifyMessageId)23519);
		Net.Instance.UnRegister((ENotifyMessageId)29489);
		Net.Instance.UnRegister((ENotifyMessageId)24918);
		Net.Instance.UnRegister((ENotifyMessageId)25160);
		Net.Instance.UnRegister((ENotifyMessageId)18288);
		Net.Instance.UnRegister((ENotifyMessageId)28295);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.DoLeaveLevel, (Action)OnDoLeaveLevel);
		EventSystem.Instance.Add<string>(EEventName.InputDistribute, OnInputDistribute);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.DoLeaveLevel, (Action)OnDoLeaveLevel);
		EventSystem.Instance.Remove(EEventName.InputDistribute, (Delegate)new Action<string>(OnInputDistribute));
	}

	public void LogReportRecallClick(int entranceId, int result)
	{
		RecallQuestClickLogEvent recallQuestClickLogEvent = new RecallQuestClickLogEvent();
		recallQuestClickLogEvent.i_recall_id = entranceId;
		recallQuestClickLogEvent.i_result = result;
		LogReportController.Instance.LogReport(recallQuestClickLogEvent);
	}

	private void SendReadyForGiveUpRequest(int recallId)
	{
		RecallQuestReadyForGiveUpRequest val = RecallQuestReadyForGiveUpRequest.Create();
		val.RecallQuestId = recallId;
		Net.Instance.Call((ERequestMessageId)27176, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			RecallQuestReadyForGiveUpResponse val2 = (RecallQuestReadyForGiveUpResponse)msg;
			if (val2 != null && (int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 18020);
			}
		}), 0);
	}

	private void OnRecallQuestGiveUpNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RecallQuestGiveUpNotify val = (RecallQuestGiveUpNotify)msg;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("RecallQuestId", val.RecallQuestId);
		buffer[1] = ("TreeIncId", val.TreeIncId);
		instance.Info((ELogModule)108, (ELogAuthor)28, "回顾任务 GiveUp 通知", (ReadOnlySpan<(string, object)>)buffer);
		QuestNewController.HandleGiveUpNotify(val.RecallQuestId, val.TreeIncId, (IReadOnlyList<long>)val.FlowIncIds, SendReadyForGiveUpRequest, "任务结束打断剧情");
	}

	private void OnRecallItemBagDeltaNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		RecallItemBagDeltaNotify val = (RecallItemBagDeltaNotify)msg;
		RecallInventoryData inventoryData = RecallQuestModel.Instance.GetInventoryData();
		List<(int, int)> list = new List<(int, int)>();
		List<IProto_NormalItem> list2 = new List<IProto_NormalItem>();
		List<int> list3 = new List<int>();
		int currentEquipItemId = RouletteModel.Instance.CurrentEquipItemId;
		foreach (RecallItemBagItem item in val.Items)
		{
			int count = inventoryData.GetCount(item.ItemId);
			int count2 = item.Count;
			int num = count2 - count;
			if (count2 > 0)
			{
				inventoryData.SetItem(item.ItemId, count2);
			}
			else
			{
				inventoryData.RemoveItem(item.ItemId);
				list3.Add(item.ItemId);
				_ = item.ItemId;
			}
			EventSystem.Instance.Emit(EEventName.OnCommonItemCountAnyChange, item.ItemId, count2);
			NormalItem val2 = new NormalItem();
			val2.Id = item.ItemId;
			val2.Count = count2;
			EventSystem.Instance.Emit<IProto_NormalItem, int, int>(EEventName.OnCommonItemCountRefresh, (IProto_NormalItem)(object)val2, count2, count);
			if (num > 0)
			{
				NormalItem val3 = new NormalItem();
				val3.Id = item.ItemId;
				val3.Count = num;
				list2.Add((IProto_NormalItem)(object)val3);
				list.Add((item.ItemId, num));
			}
		}
		if (list3.Count > 0)
		{
			EventSystem.Instance.Emit(EEventName.OnRemoveCommonItem, (IReadOnlyList<int>)list3);
		}
		EventSystem.Instance.Emit(EEventName.OnAddCommonItemNotify, (IReadOnlyList<IProto_NormalItem>)list2);
		EventSystem.Instance.Emit(EEventName.OnAddCommonItemList, (IReadOnlyList<IProto_NormalItem>)list2);
		if (list.Count > 0)
		{
			ItemHintController.Instance.AddRecallItemList(list.ToArray());
		}
	}

	private void OnRecallItemBagObtainNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RecallItemBagObtainNotify val = (RecallItemBagObtainNotify)msg;
		List<RewardItemData> list = new List<RewardItemData>();
		foreach (RecallItemBagItem item in val.Items)
		{
			list.Add(new RewardItemData(item.ItemId, item.Count));
		}
		if (list.Count > 0)
		{
			ItemRewardController.Instance.DispatchPackagedReward(val.Reason, list, new List<RewardItemPackage>(), new List<RewardItemData>(), new List<RewardItemData>(), new List<RewardItemData>(), new List<RewardItemData>(), new List<RewardItemData>(), 0);
		}
	}

	private void OnRecallItemBagRemoveNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RecallItemBagRemoveNotify val = (RecallItemBagRemoveNotify)msg;
		int currentEquipItemId = RouletteModel.Instance.CurrentEquipItemId;
		bool flag = false;
		RecallInventoryData inventoryData = RecallQuestModel.Instance.GetInventoryData();
		foreach (int itemId in val.ItemIds)
		{
			inventoryData.RemoveItem(itemId);
			EventSystem.Instance.Emit(EEventName.OnCommonItemCountAnyChange, itemId, 0);
			if (currentEquipItemId == itemId)
			{
				flag = true;
			}
		}
		if (val.ItemIds.Count > 0)
		{
			EventSystem.Instance.Emit(EEventName.OnRemoveCommonItem, (IReadOnlyList<int>)val.ItemIds);
		}
		if (flag)
		{
			List<int> rouletteIdList = RouletteModel.Instance.GetCurrentExploreRouletteListData().GetRouletteIdList();
			CharacterExploreModel.Instance.SetExploreSkillId(rouletteIdList[0], EExploreSkillLayer.Roulette, "OnRecallItemBagRemoveNotify");
			RouletteController.Instance.ExploreSkillSetRequest(rouletteIdList[0]);
		}
	}

	private void OnQueryRecallItemBagResponse(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		QueryRecallItemBagResponse val = (QueryRecallItemBagResponse)msg;
		if (val == null || (int)val.ErrorCode != 0)
		{
			return;
		}
		List<(int, int)> list = new List<(int, int)>(val.Items.Count);
		foreach (RecallItemBagItem item in val.Items)
		{
			list.Add((item.ItemId, item.Count));
		}
		RecallQuestModel instance = RecallQuestModel.Instance;
		instance.GetInventoryData().InitFromFullSnapshot(list);
		InventoryModel.Instance.SetInventoryDataProxy(new RecallInventoryDataProxy(instance.GetInventoryData()));
		foreach (var item2 in list)
		{
			EventSystem.Instance.Emit(EEventName.OnCommonItemCountAnyChange, item2.Item1, item2.Item2);
		}
	}

	private void OnWorldDone()
	{
		RecallQuestModel instance = RecallQuestModel.Instance;
		if (!instance.IsInRecallInstance())
		{
			instance.ClearCachedExploreSkill();
			return;
		}
		if (instance.CacheRecallExploreSkillRouletteData != null)
		{
			ProcessRecallExploreSkillRouletteNotify(instance.CacheRecallExploreSkillRouletteData);
			instance.CacheRecallExploreSkillRouletteData = null;
		}
		RouletteController.Instance.ApplyCachedRecallExploreSkill();
		if (!instance.HasQueriedItemBag)
		{
			QuestReviewController.Instance.ResetPlayPromises();
			instance.HasQueriedItemBag = true;
			QueryRecallItemBagRequest val = QueryRecallItemBagRequest.Create();
			val.RecallId = instance.GetCurrentRecallId();
			Net.Instance.Call((ERequestMessageId)29419, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)OnQueryRecallItemBagResponse, 0);
		}
	}

	private void OnDoLeaveLevel()
	{
	}

	private void OnRecallInstSaveDataNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RecallInstSaveDataNotify val = (RecallInstSaveDataNotify)msg;
		if (val == null)
		{
			return;
		}
		List<int> list = new List<int>(val.Ids.Count);
		foreach (long id in val.Ids)
		{
			list.Add((int)id);
		}
		RecallQuestModel.Instance.SetInstanceIdsWithSaveData(val.RecallId, list);
	}

	private void OnRecallQuestListNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected I4, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		RecallQuestListNotify val = (RecallQuestListNotify)msg;
		if (!IsTrackSlotAttached)
		{
			QuestNewModel.Instance.AttachTrackSlot(new RecallQuestTrackProxy());
			IsTrackSlotAttached = true;
			Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "回顾副本：QuestTrack Slot 已挂载", default(ReadOnlySpan<(string, object)>));
		}
		List<QuestListItem> list = new List<QuestListItem>();
		foreach (RecallQuestInfo recallQuestInfo in val.RecallQuestInfos)
		{
			int recallQuestId = recallQuestInfo.RecallQuestId;
			RecallQuestModel.Instance.RecordCurrentRecallQuestId(recallQuestId);
			ERecallQuestStatus status2 = RecallQuestDefine.ToStatus((int)recallQuestInfo.Status);
			Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "下发回顾任务列表", new ReadOnlySpan<(string, object)>(("questId", (object)recallQuestId)));
			list.Add(new QuestListItem
			{
				QuestId = recallQuestId,
				State = RecallQuestDefine.ToProtoQuestState(status2),
				UpdateReason = RecallQuestDefine.ToQuestUpdateReason(ERecallStatusUpdateReason.ReLogin)
			});
		}
		QuestNewController.HandleQuestListNotify(list);
		RecallQuestModel.Instance.TryReTrackRecallQuest();
	}

	private void OnRecallQuestStatusUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected I4, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		RecallQuestStatusUpdateNotify val = (RecallQuestStatusUpdateNotify)msg;
		if (!IsTrackSlotAttached)
		{
			QuestNewModel.Instance.AttachTrackSlot(new RecallQuestTrackProxy());
			IsTrackSlotAttached = true;
		}
		int recallQuestId = val.RecallQuestId;
		RecallQuestModel.Instance.RecordCurrentRecallQuestId(recallQuestId);
		ERecallQuestStatus status2 = RecallQuestDefine.ToStatus((int)val.Status);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("questId", recallQuestId);
		buffer[1] = ("Status", val.Status);
		instance.Info((ELogModule)108, (ELogAuthor)28, "回顾任务状态变更", (ReadOnlySpan<(string, object)>)buffer);
		QuestNewController.HandleQuestStateUpdate(new QuestStateUpdateData
		{
			QuestId = recallQuestId,
			State = RecallQuestDefine.ToProtoQuestState(status2),
			UpdateReason = RecallQuestDefine.ToQuestUpdateReason(ERecallStatusUpdateReason.NotifyChange)
		});
	}

	private void OnRecallQuestFinishListNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RecallQuestFinishListNotify val = (RecallQuestFinishListNotify)msg;
		RecallQuestModel.Instance.RecordCurrentRecallQuestIds((IReadOnlyList<int>)val.RecallQuestIds);
		QuestNewController.HandleFinishListNotify(new FinishListNotifyData
		{
			QuestIds = new List<int>((IEnumerable<int>)val.RecallQuestIds),
			EmitEventName = EEventName.OnQuestFinishListNotify,
			TryChangeTrackedQuest = () =>
			{
				QuestNewController.Instance.TryChangeTrackedQuest2(null);
			}
		});
	}

	private void OnDestroyRecallQuestsNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		DestroyRecallQuestsNotify val = (DestroyRecallQuestsNotify)msg;
		RecallQuestModel.Instance.RecordCurrentRecallQuestIds((IReadOnlyList<int>)val.RecallQuestIds);
		foreach (int recallQuestId in val.RecallQuestIds)
		{
			Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "销毁回顾任务", new ReadOnlySpan<(string, object)>(("RecallId", (object)recallQuestId)));
			Quest? curTrackedQuest = QuestNewModel.Instance.GetCurTrackedQuest();
			if (curTrackedQuest != null && curTrackedQuest.Id == recallQuestId)
			{
				QuestNewModel.Instance.SetQuestTrackState(recallQuestId, bTrack: false);
			}
			ClearAcceptQuestTrack(recallQuestId);
			QuestNewModel.Instance.RemoveQuest(recallQuestId);
		}
	}

	public void ClearAcceptQuestTrack(int questId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		Quest quest = QuestNewModel.Instance.GetQuest(questId);
		if (quest == null || (int)quest.Type != 15)
		{
			return;
		}
		int canAcceptMapMarkId = quest.GetCanAcceptMapMarkId();
		if (canAcceptMapMarkId != 0)
		{
			MapModel instance = MapModel.Instance;
			TrackMapMarkParams curTrackMark = instance.GetCurTrackMark();
			if (curTrackMark != null && curTrackMark.MarkType == EMarkType.Quest && curTrackMark.MarkId == canAcceptMapMarkId)
			{
				instance.SetCurTrackMark(null);
			}
			TrackController.Instance.EndTrack(ETrackSource.Quest, canAcceptMapMarkId);
			TrackController.Instance.EndTrack(ETrackSource.MapMark, canAcceptMapMarkId);
		}
	}

	private void OnLeaveQuestRecallNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		RecallQuestModel.Instance.ClearCachedExploreSkill();
		LeaveQuestRecallNotify val = (LeaveQuestRecallNotify)msg;
		HashSet<int> hashSet = new HashSet<int>(RecallQuestModel.Instance.TakeCurrentRecallQuestIds());
		foreach (int destroyRecallQuestId in val.DestroyRecallQuestIds)
		{
			hashSet.Add(destroyRecallQuestId);
		}
		foreach (Quest quest in QuestNewModel.Instance.GetQuests())
		{
			if ((int)quest.Type == 15)
			{
				hashSet.Add(quest.Id);
			}
		}
		foreach (int item in hashSet)
		{
			Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "离开回顾销毁任务", new ReadOnlySpan<(string, object)>(("RecallId", (object)item)));
			Quest? curTrackedQuest = QuestNewModel.Instance.GetCurTrackedQuest();
			if (curTrackedQuest != null && curTrackedQuest.Id == item)
			{
				QuestNewModel.Instance.SetQuestTrackState(item, bTrack: false);
			}
			ClearAcceptQuestTrack(item);
			QuestNewModel.Instance.RemoveQuest(item);
			QuestNewModel.Instance.RemoveCanAcceptQuest(item);
			QuestNewModel.Instance.RemoveFinishedQuest(item);
		}
		if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(ERouletteType.Explore, out RouletteListDataBase value) && value is RouletteListDataExplore rouletteListDataExplore)
		{
			rouletteListDataExplore.SetExtraItemIdProxy(null);
			Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "退出回顾：探索轮盘 ExtraItemIdProxy 已还原为 Normal", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Emit(EEventName.OnSpecialItemUpdate, (int?)rouletteListDataExplore.GetExtraItemId());
		}
		if (IsTrackSlotAttached)
		{
			QuestNewModel.Instance?.DetachTrackSlot();
			IsTrackSlotAttached = false;
			Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "回顾副本：QuestTrack Slot 已卸下", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void OnRecallExploreSkillRouletteNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RecallExploreSkillRouletteNotify val = (RecallExploreSkillRouletteNotify)msg;
		if (!GameModeModel.Instance.WorldDone)
		{
			RecallQuestModel.Instance.CacheRecallExploreSkillRouletteData = val;
		}
		else
		{
			ProcessRecallExploreSkillRouletteNotify(val);
		}
	}

	private void ProcessRecallExploreSkillRouletteNotify(RecallExploreSkillRouletteNotify notify)
	{
		if (!RouletteModel.Instance.RouletteListDataMap.TryGetValue(ERouletteType.Explore, out RouletteListDataBase value))
		{
			Log.Instance.Error((ELogModule)108, (ELogAuthor)28, "收到 RecallExploreSkillRouletteNotify 但探索轮盘数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!(value is RouletteListDataExplore rouletteListDataExplore))
		{
			Log.Instance.Error((ELogModule)108, (ELogAuthor)28, "收到 RecallExploreSkillRouletteNotify 但探索轮盘数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int extraItemId = notify.ExtraItemId;
		if (rouletteListDataExplore.GetExtraItemIdProxy() is RecallExtraItemIdProxy recallExtraItemIdProxy)
		{
			recallExtraItemIdProxy.ApplyServerSnapshot(extraItemId);
			Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "回顾道具同步：复用现有 Recall Proxy 灌入服务端值", new ReadOnlySpan<(string, object)>(("ExtraItemId", (object)extraItemId)));
		}
		else
		{
			RecallExtraItemIdProxy recallExtraItemIdProxy2 = new RecallExtraItemIdProxy();
			rouletteListDataExplore.SetExtraItemIdProxy(recallExtraItemIdProxy2);
			recallExtraItemIdProxy2.ApplyServerSnapshot(extraItemId);
			Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "进入回顾：切换 ExtraItemIdProxy 为 Recall", new ReadOnlySpan<(string, object)>(("ExtraItemId", (object)extraItemId)));
		}
		if (RecallQuestModel.Instance.CacheRecallExploreSkillRouletteData == null && !RecallQuestModel.Instance.CacheRecallExploreSkillId.HasValue && extraItemId == 0)
		{
			List<int> rouletteIdList = RouletteModel.Instance.GetCurrentExploreRouletteListData().GetRouletteIdList();
			CharacterExploreModel.Instance.SetExploreSkillId(rouletteIdList[0], EExploreSkillLayer.Roulette, "OnRecallItemBagRemoveNotify");
			RouletteController.Instance.ExploreSkillSetRequest(rouletteIdList[0]);
		}
		EventSystem.Instance.Emit(EEventName.OnSpecialItemUpdate, (int?)rouletteListDataExplore.GetExtraItemId());
	}

	public void SendRecallExploreSkillRouletteSet(int itemId, Action<bool>? callback = null)
	{
		RecallExploreSkillRouletteSetRequest val = RecallExploreSkillRouletteSetRequest.Create();
		val.ExtraItemId = itemId;
		Net.Instance.Call((ERequestMessageId)20218, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			RecallExploreSkillRouletteSetResponse val2 = (RecallExploreSkillRouletteSetResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorId == 0)
			{
				callback?.Invoke(obj: true);
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 25830);
				callback?.Invoke(obj: false);
			}
		}), 0);
	}

	private void OnRecallInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RecallInfoNotify val = (RecallInfoNotify)msg;
		Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "回顾任务信息推送", new ReadOnlySpan<(string, object)>(("RecallIds", (object)val.RecallInfos)));
		RecallQuestModel.Instance.SetPastRecallIds((IReadOnlyList<RecallInfo>)val.RecallInfos);
	}

	private void OnTraceRecallQuestNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int recallQuestId = ((TraceRecallQuestNotify)msg).RecallQuestId;
		if (QuestNewModel.Instance.GetQuest(recallQuestId) == null)
		{
			Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "回顾任务跟踪目标修改：本地未找到对应Quest，忽略 Notify", new ReadOnlySpan<(string, object)>(("RecallQuestId", (object)recallQuestId)));
			return;
		}
		Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "回顾任务跟踪目标修改", new ReadOnlySpan<(string, object)>(("RecallQuestId", (object)recallQuestId)));
		QuestNewController.NotifyTraceQuestFromServer(recallQuestId);
	}

	private void OnPlayerRecallInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int curRecallId = ((PlayerRecallInfoNotify)msg).CurRecallId;
		Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "玩家当前回顾信息推送", new ReadOnlySpan<(string, object)>(("CurRecallId", (object)curRecallId)));
		RecallQuestModel.Instance.SetCurrentRecallId(curRecallId);
	}

	private void OnRecallMapMarkInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (MapMarkShowInfo mapMarkShowInfo in ((RecallMapMarkInfoNotify)msg).MapMarkShowInfos)
		{
			MapModel.Instance.SetMarkExtraShowState(mapMarkShowInfo.MarkId, needFocus: false, (MapMarkShowFlag)mapMarkShowInfo.ShowFlag);
		}
	}

	private void OnRecallMapMarkUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		MapMarkShowInfo markInfo = ((RecallMapMarkUpdateNotify)msg).MarkInfo;
		if (markInfo != null)
		{
			MapModel.Instance.SetMarkExtraShowState(markInfo.MarkId, needFocus: false, (MapMarkShowFlag)markInfo.ShowFlag);
		}
	}

	public void RequestRecallQuestFinishAction(int questId, int nodeId, int actionId, ActionTime actTime)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		RecallQuestFinishActionRequest val = RecallQuestFinishActionRequest.Create();
		val.RecallQuestId = questId;
		val.NodeId = nodeId;
		val.ActionId = actionId;
		val.ActTime = actTime;
		Net.Instance.Call((ERequestMessageId)23709, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			RecallQuestFinishActionResponse val2 = (RecallQuestFinishActionResponse)msg;
			if (val2 != null && (int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 23111);
			}
		}), 0);
	}

	public void RequestRecallAction(int questId, int nodeId, int actionId, ActionTime actTime)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		RecallQuestActionRequest val = RecallQuestActionRequest.Create();
		val.RecallQuestId = questId;
		val.NodeId = nodeId;
		val.ActionId = actionId;
		val.ActTime = actTime;
		Net.Instance.Call((ERequestMessageId)24826, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			RecallQuestActionResponse val2 = (RecallQuestActionResponse)msg;
			if (val2 != null && (int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 22724);
			}
		}), 0);
	}

	public void RequestRecallQuestNpcMoveOver(long entityId)
	{
		RecallQuestNpcMoveOverRequest val = RecallQuestNpcMoveOverRequest.Create();
		val.EntityId = entityId;
		Net.Instance.Call((ERequestMessageId)19796, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			RecallQuestNpcMoveOverResponse val2 = (RecallQuestNpcMoveOverResponse)msg;
			if (val2 != null && (int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 28003);
			}
		}), 0);
	}

	public void RequestRecallTeleportToMarkId(int markId)
	{
		RecallTeleportToMarkIdRequest val = RecallTeleportToMarkIdRequest.Create();
		val.MarkId = markId;
		Net.Instance.Call((ERequestMessageId)21693, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			RecallTeleportToMarkIdResponse val2 = (RecallTeleportToMarkIdResponse)msg;
			if (val2 != null && (int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 21293);
			}
		}), 0);
	}

	public void RequestRecallFinishActionEnd(List<int> questIds)
	{
		RecallQuestFinishActionEndRequest val = RecallQuestFinishActionEndRequest.Create();
		foreach (int questId in questIds)
		{
			val.RecallQuestId.Add(questId);
		}
		Net.Instance.Call((ERequestMessageId)21535, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			RecallQuestFinishActionEndResponse val2 = (RecallQuestFinishActionEndResponse)msg;
			if (val2 != null && (int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 21871);
			}
		}), 0);
	}

	public void RequestItemUse(int configId, int count, Action<Nullable> callBack)
	{
		RecallItemUseRequest val = RecallItemUseRequest.Create();
		val.ItemId = configId;
		val.Count = count;
		Net.Instance.Call((ERequestMessageId)23998, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)responseItemUse, 0);
		void responseItemUse(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			RecallItemUseResponse val2 = (RecallItemUseResponse)msg;
			callBack((val2 != null) ? new Nullable(val2.ErrCode) : ((Nullable)null));
		}
	}

	public void RequestStartRecall(int recallId, bool bContinue)
	{
		if (!SubPackageDownLoadModel.Instance.CheckAndDownLoadRecallResource(recallId))
		{
			Log.Instance.Info((ELogModule)304, (ELogAuthor)5, "回顾资源不完备，需要下载对应任务资源", new ReadOnlySpan<(string, object)>(("recallId", (object)recallId)));
		}
		else if (QuestNewModel.Instance.IsInFocusMode())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CloseFocusQuestTips);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				int curFocusQuestId = QuestNewModel.Instance.GetCurFocusQuestId();
				QuestNewController.Instance.RequestCancelQuestFocusMode(curFocusQuestId, () =>
				{
					StartRecall(recallId, bContinue);
				});
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			StartRecall(recallId, bContinue);
		}
	}

	private void StartRecall(int recallId, bool bContinue)
	{
		StartRecallRequest val = StartRecallRequest.Create();
		val.RecallId = recallId;
		val.Continue = bContinue;
		Net.Instance.Call((ERequestMessageId)29155, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Expected Obj, but got Unknown
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			StartRecallResponse val2 = (StartRecallResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24478);
			}
			else
			{
				Log instance = Log.Instance;
				(string, object) reference = ("CanContinue", (val2 != null) ? new bool?(val2.CanContinue) : ((bool?)null));
				instance.Info((ELogModule)108, (ELogAuthor)28, "开始回顾", new ReadOnlySpan<(string, object)>(in reference));
				RecallQuestModel.Instance.SetCurrentRecallId(recallId);
				bool flag = val2 != null && val2.CanContinue;
				if (!flag)
				{
					QuestReviewModel.Instance.ClearRecallLocalState();
				}
				QuestReviewController.Instance.ResetPlayPromises();
				QuestRecallInstCtx questRecallInstCtx = new QuestRecallInstCtx
				{
					RecallId = recallId,
					Continue = flag
				};
				List<int> list = FormationModel.Instance.CurrentFormationData?.RoleIdList;
				InstanceDungeonModel.Instance.InstanceEnterContentText.QuestRecallInstCtx = questRecallInstCtx;
				InstanceDungeonController.Instance.PrewarTeamFightRequest(val2.EnterInstId, (list == null) ? new List<int>() : new List<int>(list));
			}
		}), 0);
	}

	private void OnInputDistribute(string input)
	{
		if (GameModeController.Instance.IsInInstance() && input == "功能菜单" && RecallQuestModel.Instance.IsInRecallInstance() && !LevelEventLockInputState.Instance.InputLimitEsc)
		{
			UiManager.Instance.OpenView(EUiViewName.RecallFunctionView);
		}
	}

	public static RecallQuestController GetOrCreateInstance()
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
		_Instance = new RecallQuestController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RecallQuestController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
