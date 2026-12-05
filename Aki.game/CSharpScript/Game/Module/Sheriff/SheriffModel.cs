using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Sheriff;

[Model(0)]
public class SheriffModel : ModelBase
{
	protected Dictionary<int, List<int>> ClueListMap = new Dictionary<int, List<int>>();

	protected Dictionary<int, SheriffAnomalyInfo> AnomalyInfoMap = new Dictionary<int, SheriffAnomalyInfo>();

	protected Dictionary<int, SheriffCriminalInfo> CriminalInfoMap = new Dictionary<int, SheriffCriminalInfo>();

	protected Dictionary<int, int> ZoneItemCountMap = new Dictionary<int, int>();

	public Dictionary<int, ESheriffAnomalyState> GmAnomalyStateMap = new Dictionary<int, ESheriffAnomalyState>();

	public int LastCacheAnomaly;

	public int LastCacheClue;

	private bool ShopRedDotChecked = true;

	private static SheriffModel? _Instance;

	public PayShopDefine.EPayShopTabType ShopId => PayShopDefine.EPayShopTabType.SheriffShop;

	public static SheriffModel Instance => _Instance;

	public SheriffActivityData GetActivityData()
	{
		return SheriffController.Instance.GetActivityData();
	}

	public List<int> GetClueListByAnomalyId(int anomalyId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (ClueListMap.Count == 0)
		{
			foreach (SheriffClue item in SheriffConfig.Instance.GetAllClueConfig())
			{
				SheriffClue current = item;
				if (!ClueListMap.ContainsKey(current.SheriffAnomalyId))
				{
					ClueListMap[current.SheriffAnomalyId] = new List<int>();
				}
				ClueListMap[current.SheriffAnomalyId].Add(current.Id);
			}
		}
		if (ClueListMap.TryGetValue(anomalyId, out List<int> value))
		{
			return value;
		}
		return new List<int>();
	}

	public int GetAnomalyProgressPercent(int anomalyId)
	{
		return GetAnomalyInfo(anomalyId)?.Progress ?? 0;
	}

	public bool CheckGameplayActivated(int anomalyId)
	{
		SheriffAnomalyInfo anomalyInfo = GetAnomalyInfo(anomalyId);
		if (anomalyInfo == null)
		{
			return false;
		}
		return anomalyInfo.State > ESheriffAnomalyState.UnActivated;
	}

	public bool CheckInBehaviorTreeRange(int anomalyId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SheriffAnomaly value = SheriffConfig.Instance.GetAnomalyConfigById(anomalyId).Value;
		return GeneralLogicTreeModel.Instance.GetBehaviorTreeByConfigId((BtType)2, value.MainBTId) != null;
	}

	public bool IsBehaviorTreeTracking(int anomalyId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SheriffAnomaly value = SheriffConfig.Instance.GetAnomalyConfigById(anomalyId).Value;
		return GeneralLogicTreeModel.Instance.GetBehaviorTreeByConfigId((BtType)2, value.MainBTId)?.IsTracking() ?? false;
	}

	public string GetCurrentBehaviorTreeNodeText(int anomalyId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SheriffAnomaly value = SheriffConfig.Instance.GetAnomalyConfigById(anomalyId).Value;
		BaseBehaviorTree behaviorTreeByConfigId = GeneralLogicTreeModel.Instance.GetBehaviorTreeByConfigId((BtType)2, value.MainBTId);
		if (behaviorTreeByConfigId == null)
		{
			return "";
		}
		string result = "";
		foreach (BehaviorNodeBase currentActiveChildQuestNode in behaviorTreeByConfigId.GetCurrentActiveChildQuestNodes())
		{
			if (!StringUtils.IsBlank(currentActiveChildQuestNode.MultiTrackText) && currentActiveChildQuestNode.TrackTextConfig != null)
			{
				result = currentActiveChildQuestNode.TrackTextConfig;
			}
		}
		return result;
	}

	public bool CheckInReasoningNode(int anomalyId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		SheriffAnomaly value = SheriffConfig.Instance.GetAnomalyConfigById(anomalyId).Value;
		BaseBehaviorTree behaviorTreeByConfigId = GeneralLogicTreeModel.Instance.GetBehaviorTreeByConfigId((BtType)2, value.MainBTId);
		if (behaviorTreeByConfigId == null)
		{
			return false;
		}
		string bTParamName = value.BTParamName;
		VarDefinePb treeVarByKey = behaviorTreeByConfigId.GetTreeVarByKey(bTParamName);
		if (treeVarByKey == null)
		{
			return false;
		}
		if (treeVarByKey == null)
		{
			return false;
		}
		return treeVarByKey.Boolean;
	}

	public List<PayShopGoods> GetShopDataList(int level)
	{
		return PayShopModel.Instance.GetPayShopTabData(ShopId, level);
	}

	public (int Spent, int AllNum, int Held) GetShopGoodsPriceInfo()
	{
		List<int> payShopInfoMoney = PayShopModel.Instance.GetPayShopInfoMoney(ShopId);
		int num = ((payShopInfoMoney.Count > 0) ? payShopInfoMoney[0] : 0);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(num);
		int num2 = 0;
		int num3 = 0;
		foreach (int payShopTabId in PayShopModel.Instance.GetPayShopTabIdList(ShopId, sort: false))
		{
			foreach (PayShopGoods payShopTabDatum in PayShopModel.Instance.GetPayShopTabData(ShopId, payShopTabId, isSort: false))
			{
				IPriceData priceData = payShopTabDatum.GetPriceData();
				if (priceData.CurrencyId == num)
				{
					PayShopGoodsData goodsData = payShopTabDatum.GetGoodsData();
					num3 += priceData.NowPrice * goodsData.BuyLimit;
					num2 += priceData.NowPrice * goodsData.BoughtCount;
				}
			}
		}
		return (Spent: num2, AllNum: num3, Held: itemCountByConfigId);
	}

	public int GetShopItemCount()
	{
		int num = 0;
		foreach (int value in ZoneItemCountMap.Values)
		{
			num += value;
		}
		return num;
	}

	public int GetShopCurrencyId()
	{
		List<int> payShopInfoMoney = PayShopModel.Instance.GetPayShopInfoMoney(ShopId);
		if (payShopInfoMoney.Count <= 0)
		{
			return 0;
		}
		return payShopInfoMoney[0];
	}

	private bool HasShopAffordableGoods()
	{
		int shopCurrencyId = GetShopCurrencyId();
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(shopCurrencyId);
		foreach (int payShopTabId in PayShopModel.Instance.GetPayShopTabIdList(ShopId, sort: false))
		{
			foreach (PayShopGoods payShopTabDatum in PayShopModel.Instance.GetPayShopTabData(ShopId, payShopTabId, isSort: false))
			{
				if (!payShopTabDatum.IsLocked() && payShopTabDatum.IfCanBuy() && !payShopTabDatum.IsSoldOut() && payShopTabDatum.CheckGoodIfShow())
				{
					IPriceData priceData = payShopTabDatum.GetPriceData();
					if (priceData.CurrencyId == shopCurrencyId && itemCountByConfigId >= priceData.NowPrice)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool CheckShopRedDot()
	{
		if (!ShopRedDotChecked)
		{
			return HasShopAffordableGoods();
		}
		return false;
	}

	public void ReArmShopRedDot()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.SheriffShopView))
		{
			ShopRedDotChecked = false;
			EmitShopRedDotRefresh();
		}
	}

	public void ClearShopRedDot()
	{
		ShopRedDotChecked = true;
		EmitShopRedDotRefresh();
	}

	private void EmitShopRedDotRefresh()
	{
		int activityId = SheriffController.Instance.ActivityId;
		if (activityId > 0)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
		}
		EventSystem.Instance.Emit(EEventName.OnSheriffShopRedDotRefresh);
	}

	public void UpdateZoneInfo(IEnumerable<SheriffZoneInfo> info)
	{
		foreach (SheriffZoneInfo item in info)
		{
			UpdateAnomalyInfo((IReadOnlyList<SheriffAnomalyInfo>)item.AnomalyInfos, item.ZoneId);
			UpdateCriminalInfo((IEnumerable<SheriffCriminalInfo>)item.CriminalInfos, item.ZoneId);
			ZoneItemCountMap[item.ZoneId] = (int)item.ItemCount;
		}
	}

	public void UpdateZoneItemCount(int zoneId, int itemCount)
	{
		ZoneItemCountMap[zoneId] = itemCount;
	}

	public void UpdateAnomalyInfo(IReadOnlyList<SheriffAnomalyInfo> info, int? zoneId = null)
	{
		int num = info.Count - 1;
		for (int i = 0; i < info.Count; i++)
		{
			SheriffAnomalyInfo val = info[i];
			if (!AnomalyInfoMap.ContainsKey(val.AnomalyId))
			{
				AnomalyInfoMap[val.AnomalyId] = new SheriffAnomalyInfo();
			}
			SheriffAnomalyInfo sheriffAnomalyInfo = AnomalyInfoMap[val.AnomalyId];
			if (i == num)
			{
				List<int> clueIds = sheriffAnomalyInfo.ClueIds;
				LastCacheAnomaly = val.AnomalyId;
				List<int> list = ((val.ClueIds != null) ? new List<int>((IEnumerable<int>)val.ClueIds) : new List<int>());
				int lastCacheClue = 0;
				foreach (int item in list)
				{
					if (!clueIds.Contains(item))
					{
						lastCacheClue = item;
						break;
					}
				}
				LastCacheClue = lastCacheClue;
			}
			sheriffAnomalyInfo.UpdateByProto(val, zoneId);
		}
		Log.Instance.Info((ELogModule)344, (ELogAuthor)78, $"UpdateAnomalyInfo LastCacheAnomaly={LastCacheAnomaly} LastCacheClue={LastCacheClue}", default(ReadOnlySpan<(string, object)>));
	}

	public void UpdateCriminalInfo(IEnumerable<SheriffCriminalInfo> info, int? zoneId = null)
	{
		foreach (SheriffCriminalInfo item in info)
		{
			if (!CriminalInfoMap.ContainsKey(item.CriminalId))
			{
				CriminalInfoMap[item.CriminalId] = new SheriffCriminalInfo();
			}
			SheriffCriminalInfo sheriffCriminalInfo = CriminalInfoMap[item.CriminalId];
			sheriffCriminalInfo.UpdateByProto(item, zoneId);
			if (AnomalyInfoMap.TryGetValue(sheriffCriminalInfo.AnomalyId, out SheriffAnomalyInfo value))
			{
				value.CalAnomalyState();
			}
		}
	}

	public SheriffAnomalyInfo? GetAnomalyInfo(int anomalyId)
	{
		AnomalyInfoMap.TryGetValue(anomalyId, out SheriffAnomalyInfo value);
		return value;
	}

	public SheriffCriminalInfo? GetCriminalInfo(int criminalId)
	{
		CriminalInfoMap.TryGetValue(criminalId, out SheriffCriminalInfo value);
		return value;
	}

	public void CheckNeedOpenReportPop()
	{
		foreach (var (_, sheriffAnomalyInfo2) in AnomalyInfoMap)
		{
			if (sheriffAnomalyInfo2.NeedOpenReport)
			{
				sheriffAnomalyInfo2.NeedOpenReport = false;
				SheriffController.Instance.OpenSheriffReportPop(sheriffAnomalyInfo2.CriminalId, bothPage: false);
				break;
			}
		}
	}

	public (int ArrestedCount, int TotalCount) GetCriminalProgress()
	{
		int num = 0;
		int num2 = 0;
		foreach (SheriffCriminalInfo value in CriminalInfoMap.Values)
		{
			SheriffAnomalyInfo anomalyInfo = GetAnomalyInfo(value.AnomalyId);
			if (anomalyInfo != null && anomalyInfo.MarkId != 0)
			{
				num2++;
				if (value.State == ESheriffCriminalState.Arrested)
				{
					num++;
				}
			}
		}
		return (ArrestedCount: num, TotalCount: num2);
	}

	public (int CompletedCount, int TotalCount) GetAnomalyProgress()
	{
		int num = 0;
		int num2 = 0;
		foreach (SheriffAnomalyInfo value in AnomalyInfoMap.Values)
		{
			if (value.MarkId != 0)
			{
				num2++;
				if (value.State == ESheriffAnomalyState.Completed)
				{
					num++;
				}
			}
		}
		return (CompletedCount: num, TotalCount: num2);
	}

	public List<SheriffCriminalInfo> GetCriminalList(int zoneId)
	{
		List<SheriffCriminalInfo> list = new List<SheriffCriminalInfo>();
		foreach (SheriffCriminalInfo value in CriminalInfoMap.Values)
		{
			if (value.ZoneId == zoneId)
			{
				SheriffAnomalyInfo? anomalyInfo = GetAnomalyInfo(value.AnomalyId);
				if (anomalyInfo == null || anomalyInfo.MarkId != 0)
				{
					list.Add(value);
				}
			}
		}
		return list;
	}

	public SheriffQuestState GetQuestState(int zoneId, ESheriffQuestType questType)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		IReadOnlyList<SheriffQuest> questConfigByZoneId = SheriffConfig.Instance.GetQuestConfigByZoneId(zoneId);
		if (questConfigByZoneId != null)
		{
			foreach (SheriffQuest item in questConfigByZoneId)
			{
				SheriffQuest current = item;
				if (current.QuestType == (int)questType)
				{
					list2.Add(current.QuestId);
					if (!QuestNewModel.Instance.CheckQuestFinished(current.QuestId))
					{
						list.Add(current.QuestId);
					}
				}
			}
		}
		return new SheriffQuestState
		{
			UnFinishList = list,
			TotalList = list2
		};
	}

	public int GetTodoCount()
	{
		int num = 0;
		foreach (SheriffAnomalyInfo value in AnomalyInfoMap.Values)
		{
			if (value.MarkId != 0 && value.State != ESheriffAnomalyState.Completed && value.State != ESheriffAnomalyState.Lock)
			{
				num++;
			}
		}
		return num;
	}

	public int GetTargetAnomalyMarkId()
	{
		foreach (SheriffAnomalyInfo value in AnomalyInfoMap.Values)
		{
			if (!CheckInBehaviorTreeRange(value.AnomalyId))
			{
				MapModel instance = MapModel.Instance;
				if (instance == null || !instance.IsMarkTracking(value.MarkId))
				{
					continue;
				}
			}
			return value.MarkId;
		}
		int num = 0;
		foreach (SheriffAnomalyInfo value2 in AnomalyInfoMap.Values)
		{
			if (value2.MarkId != 0)
			{
				if (num == 0)
				{
					num = value2.MarkId;
				}
				if (value2.State != ESheriffAnomalyState.Completed && value2.State != ESheriffAnomalyState.Lock)
				{
					return value2.MarkId;
				}
			}
		}
		return num;
	}

	public int GetAnomalyCurrentPercent(int anomalyId)
	{
		return GetAnomalyInfo(anomalyId)?.Progress ?? 0;
	}

	public int GetTargetMapMarkIdByQuestIds(List<int> questIds)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (questIds.Count == 0)
		{
			return num;
		}
		int num2 = 1000;
		Vector playerPosition = WorldMapModel.Instance.GetPlayerPosition();
		playerPosition.DivisionEqual((double)num2);
		double num3 = double.MaxValue;
		SheriffQuest value;
		foreach (int questId in questIds)
		{
			Nullable questConfigByQuestId = SheriffConfig.Instance.GetQuestConfigByQuestId(questId);
			MapConfig instance = MapConfig.Instance;
			value = questConfigByQuestId.Value;
			Nullable configMark = instance.GetConfigMark(value.MarkId);
			MapMark value2;
			if (QuestNewModel.Instance.IsTrackingQuest(questId))
			{
				value2 = configMark.Value;
				num = value2.MarkId;
				break;
			}
			QuestMarkCreateInfo markByQuestId = MapModel.Instance.GetMarkByQuestId(questId);
			if (markByQuestId != null && markByQuestId.MarkId.HasValue && MapModel.Instance.GetCurTrackMark()?.MarkId == markByQuestId.MarkId)
			{
				value2 = configMark.Value;
				num = value2.MarkId;
				break;
			}
			WorldMapModel instance2 = WorldMapModel.Instance;
			value2 = configMark.Value;
			int entityConfigId = value2.EntityConfigId;
			value2 = configMark.Value;
			Vector entityPosition = instance2.GetEntityPosition(entityConfigId, value2.MapId);
			entityPosition.DivisionEqual((double)(num2 * 100));
			double num4 = Vector.DistSquared(playerPosition, entityPosition);
			if (num4 < num3)
			{
				num3 = num4;
				value2 = configMark.Value;
				num = value2.MarkId;
			}
		}
		if (num == 0)
		{
			value = SheriffConfig.Instance.GetQuestConfigByQuestId(questIds[0]).Value;
			return value.MarkId;
		}
		return num;
	}

	public bool IsShortcutShowMainBoard(BaseBehaviorTree tree)
	{
		ITrackCustomBoard? currentNodeCustomTrackBoard = tree.GetCurrentNodeCustomTrackBoard();
		if (((currentNodeCustomTrackBoard != null) ? currentNodeCustomTrackBoard.SheriffMainBoard : null) != null)
		{
			return true;
		}
		foreach (BehaviorNodeBase currentActiveLogicNode in tree.GetCurrentActiveLogicNodes())
		{
			if (currentActiveLogicNode is LogicNodeBase { TrackCustomBoard: var trackCustomBoard } && ((trackCustomBoard != null) ? trackCustomBoard.SheriffMainBoard : null) != null)
			{
				return true;
			}
		}
		return false;
	}

	public static SheriffModel GetOrCreateInstance()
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
		_Instance = new SheriffModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SheriffModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
