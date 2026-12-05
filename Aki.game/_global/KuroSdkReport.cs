using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class KuroSdkReport : Singleton
{
	private const int KILLPHANTOMMISSION = 139000025;

	private const int CAPTUREPHANTOMMISSION = 139000026;

	private const int CHAPTERCPRE1 = 139000025;

	private const int CHAPTERCPRE2 = 139000026;

	private const int CHAPTERC11 = 139000027;

	private const int CHAPTERC12 = 139000029;

	private const int CHAPTERC13 = 139000030;

	private const int CHAPTERC14 = 139000031;

	private const int CHAPTERC15 = 114000020;

	private const int CHAPTERC16 = 140000004;

	private const int KILLPHANTOMSTEP1 = 6;

	private const int KILLPHANTOMSTEP2 = 10;

	private const int KILLPHANTOMSTEP3 = 91;

	private const int KILLPHANTOMSTEP4 = 132;

	private const int GOJINZHOU = 16;

	private const int STARTFLOW = 1;

	private const int STARTSTATE = 1;

	private const int RECHARGEONE = 1;

	private const int RECHARGETWO = 2;

	private const int RECHARGETHREE = 3;

	private const int RECHARGEFOUR = 4;

	private const int RECHARGEFIVE = 5;

	private const int RECHARGESIX = 6;

	private const int REPORTLEVEL8 = 8;

	private const int REPORTLEVEL10 = 10;

	private const int REPORTLEVEL12 = 12;

	private const int REPORTLEVEL15 = 15;

	private const int REPORTLEVEL20 = 20;

	private const int REPORTLEVEL25 = 25;

	private const int REPORTLEVEL30 = 30;

	private const int REPORTLEVEL35 = 35;

	private const int REPORTLEVEL40 = 40;

	private const int REPORTLEVEL45 = 45;

	private const string CREATEROLEEVENTID = "101104";

	private const string BATTLEEVENTID = "101803";

	private const string QUESTEVENTID = "101805";

	private const string FLOWEVENTID = "123000";

	private const string NORMALGACHAPOOLREPORTSTATEKEY = "NORMALGACHAPOOLREPORTSTATEKEY";

	private const string HIGHGACHAPOOLREPORTSTATEKEY = "HIGHGACHAPOOLREPORTSTATEKEY";

	private const string ROUGEFINISHSTATEKEY = "ROUGEFINISHSTATEKEY";

	private static KuroSdkReport? _instance;

	public static KuroSdkReport Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new KuroSdkReport();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		AddEvent();
	}

	public void Report(SdkReportData data)
	{
		HotPatchKuroSdk.Instance.ReportEvent(data);
	}

	private void AddEvent()
	{
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
		EventSystem.Instance.Add<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeChildQuestNodeStatusChange, OnChildQuestNodeStatusChange);
		EventSystem.Instance.Add(EEventName.OnPayItemSuccess, (Delegate)new Action<PayItemSuccess>(OnPayItemSuccess));
	}

	public void OnPlayerLevelChange(int level)
	{
		if (SdkReportLevel.IfNeedReport(level))
		{
			SdkReportLevel data = new SdkReportLevel(null)
			{
				Level = level
			};
			Report((SdkReportData)(object)data);
		}
	}

	public void OnPlotFinish(FlowContext context)
	{
		if (SdkReportStartFlow.IfNeedReport(context.FlowId, context.FlowStateId))
		{
			SdkReportStartFlow data = new SdkReportStartFlow(null)
			{
				FlowId = context.FlowId
			};
			Report((SdkReportData)(object)data);
		}
	}

	public void OnSdkPay()
	{
		SdkReportPay data = new SdkReportPay(null);
		Report((SdkReportData)(object)data);
	}

	public void OnPayShopDirectBuy(int shopItemId)
	{
		if (SdkReportDirectBuy.IfNeedReport(shopItemId))
		{
			SdkReportDirectBuy data = new SdkReportDirectBuy(null)
			{
				PayItemId = shopItemId
			};
			Report((SdkReportData)(object)data);
		}
	}

	public void OnChapterStart(int chapterId, int chapterState)
	{
	}

	private void OnPayItemSuccess(PayItemSuccess payItem)
	{
		if (SdkReportRecharge.IfNeedReport(payItem.PayItemId))
		{
			SdkReportRecharge data = new SdkReportRecharge(null)
			{
				PayItemId = payItem.PayItemId
			};
			Report((SdkReportData)(object)data);
		}
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason _)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		if (SdkReportQuestFinish.IfNeedReport(questId))
		{
			SdkReportQuestFinish data = new SdkReportQuestFinish(null)
			{
				QuestId = questId
			};
			Report((SdkReportData)(object)data);
		}
		if (SdkReportChapter.IfNeedReport(questId, 0) && (int)state == 3)
		{
			SdkReportChapter data2 = new SdkReportChapter(null)
			{
				TreeConfigId = questId
			};
			Report((SdkReportData)(object)data2);
		}
	}

	private void OnChildQuestNodeStatusChange(GeneralContext context, ChildQuestNodeStatus oldStatus, ChildQuestNodeStatus newStatus, ENodeStatusUpdateReason _)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		if (context.Type == EGeneralContextType.GeneralLogicTree)
		{
			int? num = (context as GeneralLogicTreeContext)?.TreeConfigId;
			int? num2 = (context as GeneralLogicTreeContext)?.NodeId;
			if (num.HasValue && num2.HasValue && SdkReportBattleTech.IfNeedReport(num.Value, num2.Value) && (int)newStatus == 4)
			{
				SdkReportBattleTech sdkReportBattleTech = new SdkReportBattleTech(null);
				sdkReportBattleTech.TreeConfigId = num.Value;
				sdkReportBattleTech.NodeId = num2.Value;
				Report((SdkReportData)(object)sdkReportBattleTech);
			}
		}
	}

	public void OnGachaResult(int gachaId, IReadOnlyList<GachaResult> message)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		if (gachaId == 0)
		{
			return;
		}
		GachaPoolData gachaPoolData = Array.Find(GachaModel.Instance.GetValidGachaList(), (GachaPoolData gachaPoolData2) => gachaPoolData2.GachaInfo.Id == gachaId);
		if (gachaPoolData == null)
		{
			return;
		}
		Nullable gachaViewInfo = GachaConfig.Instance.GetGachaViewInfo(gachaPoolData.PoolInfo.Id);
		if (gachaViewInfo.HasValue)
		{
			GachaViewInfo valueOrDefault = gachaViewInfo.GetValueOrDefault();
			_ = valueOrDefault.Type;
		}
		GachaDefine.EGachaViewType? eGachaViewType = null;
		if (eGachaViewType != GachaDefine.EGachaViewType.RoleUp && eGachaViewType != GachaDefine.EGachaViewType.RoleCommon)
		{
			return;
		}
		Dictionary<string, int> dictionary = LocalStorage.GetPlayer<Dictionary<string, int>>(ELocalStoragePlayerKey.SdkReportStateMap);
		if (dictionary != null && ((eGachaViewType == GachaDefine.EGachaViewType.RoleUp && dictionary.TryGetValue("HIGHGACHAPOOLREPORTSTATEKEY", out var value) && value == 1) || (eGachaViewType == GachaDefine.EGachaViewType.RoleCommon && dictionary.TryGetValue("NORMALGACHAPOOLREPORTSTATEKEY", out var value2) && value2 == 1)))
		{
			return;
		}
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, int>();
		}
		foreach (GachaResult item in message)
		{
			GachaReward gachaReward = item.GachaReward;
			int? num = ((gachaReward != null) ? new int?(gachaReward.ItemId) : ((int?)null));
			Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(num.Value);
			if (!roleInfoById.HasValue)
			{
				continue;
			}
			RoleInfo value3 = roleInfoById.Value;
			if (value3.QualityId >= 5)
			{
				if (eGachaViewType == GachaDefine.EGachaViewType.RoleUp)
				{
					SdkReportFirstUpFiveStarHero data = new SdkReportFirstUpFiveStarHero(null);
					Report((SdkReportData)(object)data);
					dictionary["HIGHGACHAPOOLREPORTSTATEKEY"] = 1;
					LocalStorage.SetPlayer(ELocalStoragePlayerKey.SdkReportStateMap, dictionary);
					break;
				}
				if (eGachaViewType == GachaDefine.EGachaViewType.RoleCommon)
				{
					SdkReportFirstNormalFiveStarHero data2 = new SdkReportFirstNormalFiveStarHero(null);
					Report((SdkReportData)(object)data2);
					dictionary["NORMALGACHAPOOLREPORTSTATEKEY"] = 1;
					LocalStorage.SetPlayer(ELocalStoragePlayerKey.SdkReportStateMap, dictionary);
					break;
				}
			}
		}
	}

	public void OnRougeFinish()
	{
		Dictionary<string, int> dictionary = LocalStorage.GetPlayer<Dictionary<string, int>>(ELocalStoragePlayerKey.SdkReportStateMap);
		if (dictionary == null || !dictionary.TryGetValue("ROUGEFINISHSTATEKEY", out var value) || value != 1)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, int>();
			}
			SdkReportGetRougeLevel60 data = new SdkReportGetRougeLevel60(null);
			Report((SdkReportData)(object)data);
			dictionary["ROUGEFINISHSTATEKEY"] = 1;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.SdkReportStateMap, dictionary);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		KuroSdkReport? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static KuroSdkReport()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
