using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

[Controller(0)]
public class RouletteController : UiControllerBase
{
	private UPrefabAsset? PreloadedRouletteMainUi;

	private string PreloadedRouletteMainUiPath = string.Empty;

	private int RouletteMainUiPreloadId = -1;

	private int RouletteMainUiPreloadVersion;

	private static RouletteController? _Instance;

	public static RouletteController Instance => _Instance;

	protected override bool OnInit()
	{
		InputManager.Instance.RegisterOpenViewFunc(EUiViewName.PhantomExploreSetView, OpenView);
		return true;
	}

	protected override bool OnClear()
	{
		ClearPreloadedRouletteMainUi();
		return true;
	}

	private void OpenView()
	{
		Instance.OpenAssemblyView();
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24751, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			VisionExploreSkillNotify val = (VisionExploreSkillNotify)msg;
			if (val != null)
			{
				Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "推送探索技能设置更新信息", default(ReadOnlySpan<(string, object)>));
				int exploreSkill = val.ExploreSkill;
				RecallQuestModel instance = RecallQuestModel.Instance;
				if (instance.IsInRecallInstance())
				{
					instance.RecallExploreSkillRevision++;
					if (!GameModeModel.Instance.WorldDone)
					{
						instance.CacheRecallExploreSkillId = exploreSkill;
						Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "缓存回顾探索技能，等待替换轮盘初始化", new ReadOnlySpan<(string, object)>(("SkillId", (object)exploreSkill)));
						return;
					}
				}
				SyncVehicleIntegrationRouletteEquipSkill(exploreSkill);
				CharacterExploreModel.Instance.SetDefaultExploreSkillId(exploreSkill);
				RouletteModel.Instance.CurrentExploreSkillId = exploreSkill;
			}
		}));
		Net.Instance.Register((ENotifyMessageId)26061, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			ExploreSkillRouletteUpdateNotify val = (ExploreSkillRouletteUpdateNotify)msg;
			if (val != null)
			{
				Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "推送当前轮盘保存的数据", default(ReadOnlySpan<(string, object)>));
				RouletteModel.Instance.UpdateRouletteData((IReadOnlyList<ExploreSkillRoulette>)val.RouletteInfo);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)15900, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			ExploreToolUpdateNotify val = (ExploreToolUpdateNotify)msg;
			if (val != null)
			{
				Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "推送探索技能解锁", new ReadOnlySpan<(string, object)>(("Id", (object)val.SkillId)));
				RouletteModel.Instance.UnlockExploreSkill(val.SkillId);
				RouletteModel.Instance.GenerateOwnedVehicles();
			}
		}));
		Net.Instance.Register((ENotifyMessageId)25057, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			ExploreToolAllNotify val = (ExploreToolAllNotify)msg;
			if (val != null)
			{
				Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "推送所有已解锁的探索技能及当前装备的探索技能", default(ReadOnlySpan<(string, object)>));
				RouletteModel.Instance.CreateAllUnlockExploreSkill((IEnumerable<int>)val.SkillList);
				RouletteModel.Instance.CurrentExploreSkillId = val.ExploreSkill;
				RepeatedField<int> newUnlock = val.NewUnlock;
				Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "新解锁探索技能", new ReadOnlySpan<(string, object)>(("NewUnlock", (object)newUnlock)));
				foreach (int item in newUnlock)
				{
					RouletteModel.Instance.UnlockExploreSkill(item);
				}
				RouletteModel.Instance.GenerateOwnedVehicles();
			}
		}));
	}

	private void SyncVehicleIntegrationRouletteEquipSkill(int skillId)
	{
		RecallQuestModel instance = RecallQuestModel.Instance;
		if (skillId != 7013 || instance.IsInRecallInstance() || instance.CacheRecallExploreSkillId.HasValue)
		{
			return;
		}
		RouletteModel instance2 = RouletteModel.Instance;
		if (instance2.RouletteListDataMap.TryGetValue(ERouletteType.Explore, out RouletteListDataBase value) && !value.IsRouletteReplace() && value.RouletteIdListServer.Contains(skillId))
		{
			int equipExploreSkillIdServer = value.EquipExploreSkillIdServer;
			if (instance2.IsVehicle(equipExploreSkillIdServer))
			{
				value.EquipExploreSkillIdServer = skillId;
			}
		}
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24751);
		Net.Instance.UnRegister((ENotifyMessageId)26061);
		Net.Instance.UnRegister((ENotifyMessageId)15900);
		Net.Instance.UnRegister((ENotifyMessageId)25057);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int, bool>(EEventName.CharUseSkill, OnCharUseExploreSkill);
		EventSystem.Instance.Add<int, int>(EEventName.OnItemUse, OnRefreshExploreSkillButton);
		EventSystem.Instance.Add<int, long, int>(EEventName.OnUseBuffItem, OnUseBuffItem);
		EventSystem.Instance.Add<ERouletteExploreId, int>(EEventName.OnMapExploreToolPlaceNumUpdated, OnMapExploreToolPlaceNumUpdated);
		EventSystem.Instance.Add(EEventName.OnRefreshTempFishingPointNum, (Action)OnRefreshTempFishingPointNum);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		EventSystem.Instance.Add(EEventName.OnRouletteOwnedVehiclesChanged, (Action)OnOwnedVehiclesChanged);
		EventSystem.Instance.Add(EEventName.OnRouletteVehicleIntegrationChanged, (Action)OnRouletteVehicleIntegrationChanged);
		EventSystem.Instance.Add(EEventName.OnLocalBattleBubbleEnabled, (Action)OnLocalBattleBubbleEnabled);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int, bool>(EEventName.CharUseSkill, OnCharUseExploreSkill);
		EventSystem.Instance.Remove(EEventName.OnItemUse, (Delegate)new _003C_003Ef__AnonymousDelegate8<int, int>(OnRefreshExploreSkillButton));
		EventSystem.Instance.Remove(EEventName.OnUseBuffItem, (Delegate)new Action<int, long, int>(OnUseBuffItem));
		EventSystem.Instance.Remove(EEventName.OnMapExploreToolPlaceNumUpdated, (Delegate)new Action<ERouletteExploreId, int>(OnMapExploreToolPlaceNumUpdated));
		EventSystem.Instance.Remove(EEventName.OnRefreshTempFishingPointNum, (Action)OnRefreshTempFishingPointNum);
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
		EventSystem.Instance.Remove(EEventName.OnRouletteOwnedVehiclesChanged, (Action)OnOwnedVehiclesChanged);
		EventSystem.Instance.Remove(EEventName.OnRouletteVehicleIntegrationChanged, (Action)OnRouletteVehicleIntegrationChanged);
		EventSystem.Instance.Remove(EEventName.OnLocalBattleBubbleEnabled, (Action)OnLocalBattleBubbleEnabled);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
	}

	private void OnWorldDoneAndCloseLoading()
	{
		PreloadRouletteMainUi();
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType currentType, EInputControllerMainType prevType)
	{
		if (GameModeModel.Instance.WorldDone)
		{
			PreloadRouletteMainUi();
		}
	}

	public void PreloadRouletteMainUi()
	{
		string text = UiConfig.Instance.TryGetViewInfo(EUiViewName.PhantomExploreView)?.UiPath;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (PreloadedRouletteMainUiPath == text)
		{
			UPrefabAsset? preloadedRouletteMainUi = PreloadedRouletteMainUi;
			if ((preloadedRouletteMainUi != null && ((UnrealObject)preloadedRouletteMainUi).IsValid()) || RouletteMainUiPreloadId != -1)
			{
				return;
			}
		}
		ClearPreloadedRouletteMainUi();
		PreloadedRouletteMainUiPath = text;
		int version = ++RouletteMainUiPreloadVersion;
		bool isCompleted = false;
		int rouletteMainUiPreloadId = ResourceSystem.Instance.LoadAsync<UPrefabAsset>(text, (Action<UPrefabAsset, string>)((UPrefabAsset? asset, string _) =>
		{
			isCompleted = true;
			if (version == RouletteMainUiPreloadVersion)
			{
				RouletteMainUiPreloadId = -1;
				if (asset == null || !((UnrealObject)asset).IsValid())
				{
					PreloadedRouletteMainUiPath = string.Empty;
				}
				else
				{
					PreloadedRouletteMainUi = asset;
				}
			}
		}), (EResourceLoadPriority)101, "BattleUi");
		if (!isCompleted && version == RouletteMainUiPreloadVersion)
		{
			RouletteMainUiPreloadId = rouletteMainUiPreloadId;
		}
	}

	private void ClearPreloadedRouletteMainUi()
	{
		RouletteMainUiPreloadVersion++;
		if (RouletteMainUiPreloadId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(RouletteMainUiPreloadId);
			RouletteMainUiPreloadId = -1;
		}
		PreloadedRouletteMainUi = null;
		PreloadedRouletteMainUiPath = string.Empty;
	}

	private void OnLocalBattleBubbleEnabled()
	{
		if (!FormationDataController.Instance.GlobalIsInFight)
		{
			return;
		}
		RouletteModel instance = RouletteModel.Instance;
		List<RouletteListDataBase> activatedRouletteList = instance.GetActivatedRouletteList();
		if (activatedRouletteList.Count == 0 || activatedRouletteList[0].IsRouletteReplace() || RecallQuestModel.Instance.CacheRecallExploreSkillId.HasValue || !CharacterExploreModel.Instance.CheckNeedChangeSkill(0, EExploreSkillLayer.Roulette))
		{
			return;
		}
		foreach (RouletteListDataBase value in instance.RouletteListDataMap.Values)
		{
			if ((value.RouletteType == ERouletteType.Explore || value.RouletteType == ERouletteType.Mecha) && value.IsRouletteReplace())
			{
				return;
			}
		}
		TrySwitchRouletteEquipExploreSkill(ERouletteType.Mecha, ERouletteExploreId.机甲机甲解除);
		TrySwitchRouletteEquipExploreSkill(ERouletteType.Explore, ERouletteExploreId.载具整合);
	}

	private void TrySwitchRouletteEquipExploreSkill(ERouletteType rouletteType, ERouletteExploreId exploreId)
	{
		RouletteModel instance = RouletteModel.Instance;
		if (!instance.RouletteListDataMap.TryGetValue(rouletteType, out RouletteListDataBase value) || !value.IsExploreSkillIdAllowEquip((int)exploreId) || !CheckCanExploreSkillEquip((int)exploreId))
		{
			return;
		}
		bool flag = value.IsFirstExplorePriority();
		List<int> onSettingExploreSkillIdList = instance.OnSettingExploreSkillIdList;
		if ((!flag || onSettingExploreSkillIdList.Count <= 0 || onSettingExploreSkillIdList[onSettingExploreSkillIdList.Count - 1] != (int)exploreId) && (flag || value.EquipExploreSkillIdServer != (int)exploreId) && (!flag || onSettingExploreSkillIdList.Count != 0 || instance.CurrentExploreSkillId != (int)exploreId))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("RouletteType", rouletteType);
			buffer[1] = ("SkillId", (int)exploreId);
			instance2.Info((ELogModule)61, (ELogAuthor)18, "[RouletteController] 设置轮盘探索技能", (ReadOnlySpan<(string, object)>)buffer);
			if (flag)
			{
				CharacterExploreModel.Instance.SetExploreSkillId((int)exploreId, EExploreSkillLayer.Roulette, "OnLocalBattleBubbleEnabled");
				ExploreSkillSetRequest((int)exploreId, null, autoChange: true);
			}
			else
			{
				IRouletteListSaveData rouletteListSaveData = value.GetRouletteListSaveData();
				rouletteListSaveData.EquipExploreSkillId = (int)exploreId;
				SaveRouletteDataRequest(rouletteListSaveData);
			}
		}
	}

	public void ApplyCachedRecallExploreSkill()
	{
		RecallQuestModel instance = RecallQuestModel.Instance;
		int? cacheRecallExploreSkillId = instance.CacheRecallExploreSkillId;
		if (cacheRecallExploreSkillId.HasValue)
		{
			CharacterExploreModel.Instance.SetDefaultExploreSkillId(cacheRecallExploreSkillId.Value);
			RouletteModel.Instance.CurrentExploreSkillId = cacheRecallExploreSkillId.Value;
			instance.CacheRecallExploreSkillId = null;
			Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "替换轮盘初始化完成，应用回顾探索技能", new ReadOnlySpan<(string, object)>(("SkillId", (object)cacheRecallExploreSkillId.Value)));
		}
	}

	public void ExploreSkillSetRequest(int skillId, Action<bool>? callBack = null, bool autoChange = false)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		RecallQuestModel recallModel = RecallQuestModel.Instance;
		if (recallModel.CacheRecallExploreSkillId.HasValue)
		{
			callBack?.Invoke(obj: false);
			return;
		}
		int recallSkillRevision = recallModel.RecallExploreSkillRevision;
		if (!Instance.CheckCanExploreSkillEquip(skillId))
		{
			callBack?.Invoke(obj: false);
			return;
		}
		RouletteListDataBase currentRouletteListData = RouletteModel.Instance.GetCurrentExploreRouletteListData();
		if (!currentRouletteListData.IsExploreSkillIdAllowEquip(skillId))
		{
			callBack?.Invoke(obj: false);
			return;
		}
		List<int> onSettingList = RouletteModel.Instance.OnSettingExploreSkillIdList;
		int? num = ((onSettingList.Count > 0) ? new int?(onSettingList[onSettingList.Count - 1]) : ((int?)null));
		if (!num.HasValue && RouletteModel.Instance.CurrentExploreSkillId == skillId)
		{
			callBack?.Invoke(obj: false);
			return;
		}
		if (num == skillId)
		{
			callBack?.Invoke(obj: false);
			return;
		}
		RouletteModel.Instance.OnSettingExploreSkillIdList.Add(skillId);
		VisionExploreSkillSetRequest val = VisionExploreSkillSetRequest.Create();
		val.SkillId = skillId;
		val.IsAutoChange = autoChange;
		val.RouletteType = RouletteDefine.rouletteTypeDefine[currentRouletteListData.RouletteType];
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("skillId", skillId);
		buffer[1] = ("RouletteType", currentRouletteListData.RouletteType);
		instance.Info((ELogModule)61, (ELogAuthor)38, "请求设置探索技能", (ReadOnlySpan<(string, object)>)buffer);
		Net.Instance.Call((ERequestMessageId)28168, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			VisionExploreSkillSetResponse val2 = (VisionExploreSkillSetResponse)msg;
			if (onSettingList.Count > 0)
			{
				onSettingList.RemoveAt(0);
			}
			if (recallSkillRevision != recallModel.RecallExploreSkillRevision)
			{
				callBack?.Invoke(obj: false);
			}
			else if (val2 == null)
			{
				callBack?.Invoke(obj: false);
			}
			else if ((int)val2.ErrCode == 0)
			{
				RouletteModel.Instance.CurrentExploreSkillId = val2.SkillId;
				currentRouletteListData.EquipExploreSkillIdServer = val2.SkillId;
				callBack?.Invoke(obj: true);
			}
			else
			{
				callBack?.Invoke(obj: false);
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 20563);
			}
		}), 0);
	}

	public void SaveRouletteDataRequest(IRouletteListSaveData rouletteListData, Action<bool>? callback = null)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		ExploreSkillRouletteSetRequest val = ExploreSkillRouletteSetRequest.Create();
		ExploreSkillRoulette val2 = ExploreSkillRoulette.Create();
		val2.SkillIds.AddRange((IEnumerable<int>)rouletteListData.RouletteIdList);
		val2.ExtraItemId = rouletteListData.ExtraItemId;
		val2.ExploreSkill = rouletteListData.EquipExploreSkillId;
		val.SkillRoulette = val2;
		val.RouletteType = RouletteDefine.rouletteTypeDefine[rouletteListData.RouletteType];
		Net.Instance.Call((ERequestMessageId)28195, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected I4, but got Unknown
			ExploreSkillRouletteSetResponse val3 = (ExploreSkillRouletteSetResponse)msg;
			if (val3 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val3.ErrCode == 0)
			{
				if (val3.SkillRoulette != null)
				{
					RouletteModel.Instance.UpdateRouletteDataByType((int)val3.RouletteType, val3.SkillRoulette);
				}
				callback?.Invoke(obj: true);
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, 24531);
				callback?.Invoke(obj: false);
			}
		}), 0);
	}

	public void SaveExploreRouletteExtraItemId(int equipItemId, Action<bool>? callback = null, ERouletteType rouletteType = ERouletteType.Explore)
	{
		if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(rouletteType, out RouletteListDataBase value))
		{
			switch (rouletteType)
			{
			case ERouletteType.Explore:
				(value as RouletteListDataExplore)?.GetExtraItemIdProxy().SetExtraItemId(equipItemId, callback);
				break;
			case ERouletteType.Mecha:
				(value as RouletteListDataMecha)?.GetExtraItemIdProxy().SetExtraItemId(equipItemId, callback);
				break;
			}
		}
	}

	public bool TrySetExtraItemIdForReplace(int equipItemId, ERouletteType rouletteType = ERouletteType.Explore)
	{
		RouletteListDataBase rouletteListDataBase = RouletteModel.Instance.RouletteListDataMap[rouletteType];
		return rouletteType switch
		{
			ERouletteType.Explore => (rouletteListDataBase as RouletteListDataExplore)?.SetExtraItemIdReplace(equipItemId) ?? false, 
			ERouletteType.Mecha => (rouletteListDataBase as RouletteListDataMecha)?.SetExtraItemIdReplace(equipItemId) ?? false, 
			_ => false, 
		};
	}

	public void FunctionOpenRequest(int funcId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (funcId == 0)
		{
			return;
		}
		Nullable funcDataByFuncId = RouletteModel.Instance.GetFuncDataByFuncId(funcId);
		if (funcDataByFuncId.HasValue)
		{
			Log instance = Log.Instance;
			FuncMenuWheel value = funcDataByFuncId.Value;
			(string, object) reference = ("Function Id", value.UnlockCondition);
			instance.Info((ELogModule)61, (ELogAuthor)38, "轮盘请求打开界面", new ReadOnlySpan<(string, object)>(in reference));
			value = funcDataByFuncId.Value;
			if (value.UnlockCondition > 0)
			{
				FunctionController instance2 = FunctionController.Instance;
				value = funcDataByFuncId.Value;
				instance2.OpenFunctionRelateView((EFunctionType)value.UnlockCondition);
			}
			else
			{
				value = funcDataByFuncId.Value;
				RouletteFunctionOpenController.OpenRelateView((ERouletteFuncId)value.FuncId);
			}
		}
	}

	public void EquipItemSetRequest(int itemId, Action<bool>? callBack = null, EExploreSkillLayer layer = EExploreSkillLayer.Roulette)
	{
		if (RouletteModel.Instance.IsEquipItemSelectOn)
		{
			RefreshExploreSkillButton();
			return;
		}
		CharacterExploreModel.Instance.SetExploreSkillId(3001, layer, "EquipItemSetRequest");
		Instance.ExploreSkillSetRequest(3001, callBack);
	}

	private void OnMapExploreToolPlaceNumUpdated(ERouletteExploreId phantomSkillId, int placeNum)
	{
		if (RouletteModel.Instance.CurrentExploreSkillId == (int)phantomSkillId)
		{
			RefreshExploreSkillButton();
		}
	}

	private void OnRefreshTempFishingPointNum()
	{
		if (RouletteModel.Instance.CurrentExploreSkillId == 1018)
		{
			RefreshExploreSkillButton();
		}
	}

	private void OnOwnedVehiclesChanged()
	{
		if (RouletteModel.Instance.CurrentExploreSkillId == 7013)
		{
			RefreshExploreSkillButton();
		}
	}

	private void OnRouletteVehicleIntegrationChanged()
	{
		if (RouletteModel.Instance.CurrentExploreSkillId == 7013)
		{
			RefreshExploreSkillButton();
		}
	}

	public static void RefreshExploreSkillButton()
	{
		EventSystem.Instance.Emit(EEventName.OnChangeSelectedExploreId);
		EventSystem.Instance.Emit(EEventName.OnSkillButtonSkillIdRefresh, ESkillButtonType.幻象1);
		Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "刷新探索技能按钮表现", default(ReadOnlySpan<(string, object)>));
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		Instance.OnRefreshExploreSkillButton(configId);
		int currentExploreSkillId = RouletteModel.Instance.CurrentExploreSkillId;
		if (!RouletteModel.Instance.UnlockExploreSkillDataMap.TryGetValue(currentExploreSkillId, out var value))
		{
			return;
		}
		Dictionary<int, int> dictionary = value.Cost();
		if (dictionary == null || dictionary.Count <= 0)
		{
			return;
		}
		using Dictionary<int, int>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator();
		if (enumerator.MoveNext() && enumerator.Current == configId)
		{
			RefreshExploreSkillButton();
		}
	}

	private void OnUseBuffItem(int configId, long l, int arg3)
	{
		OnRefreshExploreSkillButton(configId);
	}

	private void OnRefreshExploreSkillButton(int configId, int _ = 0)
	{
		RouletteListDataBase currentExploreRouletteListData = RouletteModel.Instance.GetCurrentExploreRouletteListData();
		int extraItemId = currentExploreRouletteListData.GetExtraItemId();
		if (configId == extraItemId)
		{
			if (InventoryModel.Instance.GetItemCountByConfigId(configId) == 0)
			{
				Instance.SaveExploreRouletteExtraItemId(0, null, currentExploreRouletteListData.RouletteType);
			}
			else
			{
				RefreshExploreSkillButton();
			}
		}
	}

	private void OnCharUseExploreSkill(int entityId, int skillId, bool isAutonomousProxy)
	{
		RouletteExploreSkillController.Instance.UseExploreSkillId(entityId, skillId);
	}

	public void OnUseEquipItem()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		int currentEquipItemId = RouletteModel.Instance.CurrentEquipItemId;
		if (!RouletteModel.Instance.IsEquipItemSelectOn)
		{
			return;
		}
		if (SpecialItemController.Instance.IsSpecialItem(currentEquipItemId))
		{
			Nullable config = SpecialItemConfig.Instance.GetConfig(currentEquipItemId);
			if (!config.HasValue)
			{
				return;
			}
			if (GameModeController.Instance.IsInInstance())
			{
				SpecialItem value = config.Value;
				if (!value.UseInstance)
				{
					ScrollingTipsController.Instance.ShowTipsById("CanNotUseInstance");
					return;
				}
			}
			InventoryController.Instance.RequestItemUse(currentEquipItemId, 1);
			Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "请求使用特殊道具", new ReadOnlySpan<(string, object)>(("道具Id", (object)currentEquipItemId)));
			RouletteModel.Instance.SendExploreToolItemUseLogData(currentEquipItemId);
			return;
		}
		if (BuffItemConfig.Instance.IsBuffItem(currentEquipItemId))
		{
			SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
			if (getCurrentTeamItem == null)
			{
				return;
			}
			ItemUseLogic.TryUseBuffItem(currentEquipItemId, 1, isDirect: true, getCurrentTeamItem.GetConfigId);
		}
		else
		{
			InventoryController.Instance.TryUseItem(currentEquipItemId);
		}
		Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "请求使用普通道具", new ReadOnlySpan<(string, object)>(("道具Id", (object)currentEquipItemId)));
		RouletteModel.Instance.SendExploreToolItemUseLogData(currentEquipItemId);
	}

	public void OpenEmptyTips()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(GetConfirmBoxConfigIdByRouletteType());
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			Instance.OpenAssemblyView(RouletteModel.Instance.GetCurrentExploreRouletteListData().RouletteType, 7, 3001);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private EConfirmBoxConfigId GetConfirmBoxConfigIdByRouletteType()
	{
		return RouletteModel.Instance.GetCurrentExploreRouletteListData().RouletteType switch
		{
			ERouletteType.Explore => EConfirmBoxConfigId.ExploreSkillEmptyEquipItemTips, 
			ERouletteType.Mecha => EConfirmBoxConfigId.MechaRouletteEmptyEquipItemTips, 
			_ => EConfirmBoxConfigId.ExploreSkillEmptyEquipItemTips, 
		};
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.PhantomExploreView, CanOpenView, "RouletteController.CanOpenView");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.PhantomExploreSetView, CanOpenSetView, "RouletteController.CanOpenSetView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.PhantomExploreView, CanOpenView);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.PhantomExploreSetView, CanOpenSetView);
	}

	private bool CanOpenView(EUiViewName viewName, object param)
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || getCurrentEntity.Entity == null)
		{
			return false;
		}
		return (param as RouletteMainViewProxyBase)?.CanOpenView() ?? false;
	}

	private bool CanOpenSetView(EUiViewName viewName, object param)
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || getCurrentEntity.Entity == null)
		{
			return false;
		}
		return (param as RouletteAssemblyViewProxy)?.CanOpenView() ?? false;
	}

	public RouletteMainViewProxyBase GetCurrentRouletteMainViewProxy()
	{
		return RouletteModel.Instance.GetCurrentExploreRouletteListData().GetRouletteMainViewProxy();
	}

	public void OpenRouletteMainView(RouletteMainViewProxyBase viewProxy)
	{
		UiManager.Instance.OpenView(EUiViewName.PhantomExploreView, viewProxy);
	}

	public bool OpenAssemblyView(ERouletteType type = ERouletteType.Explore, int? selectIndex = null, int? endSwitchSkillId = null, int? selectGridId = null, bool locateEquippableSpecialItem = false)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (type == ERouletteType.Stunt)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.MechaRootView))
			{
				return false;
			}
			UniTaskExtensions.Forget<bool>(MechaSystemController.Instance.OpenRootView(null, EUiTabViewName.MechaStuntTabView));
			return true;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomExploreSetView))
		{
			return false;
		}
		RouletteAssemblyViewProxy param = new RouletteAssemblyViewProxy
		{
			OpenParam = new RouletteAssemblyOpenParam
			{
				RouletteType = type,
				SelectGridId = selectGridId,
				SelectGridIndex = selectIndex,
				EndSwitchSkillId = (ERouletteExploreId?)endSwitchSkillId,
				LocateEquippableSpecialItem = locateEquippableSpecialItem
			}
		};
		UiManager.Instance.OpenView(EUiViewName.PhantomExploreSetView, param);
		return true;
	}

	public bool CheckCanExploreSkillEquip(int exploreSkillId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (exploreSkillId == 0)
		{
			return false;
		}
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(exploreSkillId);
		if (!exploreConfigById.HasValue)
		{
			return false;
		}
		if (exploreSkillId == 3001 && RouletteModel.Instance.CurrentEquipItemId == 0)
		{
			return false;
		}
		ExploreTools value = exploreConfigById.Value;
		return value.CanEquip;
	}

	public bool CheckCanExploreSkillEquipOnRoulette(int exploreSkillId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (exploreSkillId == 0)
		{
			return false;
		}
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(exploreSkillId);
		if (!exploreConfigById.HasValue)
		{
			return false;
		}
		if (exploreSkillId == 3001 && RouletteModel.Instance.CurrentEquipItemId == 0)
		{
			return false;
		}
		ExploreTools value = exploreConfigById.Value;
		return value.CanEquipOnRoulette;
	}

	public bool TryGetVehicleAreaUnavailableName(int exploreToolId, out string vehicleName)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		vehicleName = string.Empty;
		RouletteModel instance = RouletteModel.Instance;
		if (exploreToolId != 7013 || instance.CurrentExploreSkillId != exploreToolId)
		{
			return false;
		}
		int currentAreaVehicleId = instance.GetCurrentAreaVehicleId();
		if (currentAreaVehicleId == 0 || instance.LastUsableVehicleIsCurrentAreaPermittedVehicle || !instance.HasOwnedVehicle(currentAreaVehicleId))
		{
			return false;
		}
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(currentAreaVehicleId);
		if (exploreConfigById.HasValue)
		{
			ExploreTools value = exploreConfigById.Value;
			if (!string.IsNullOrEmpty(value.Name))
			{
				value = exploreConfigById.Value;
				vehicleName = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) ?? "";
				return !string.IsNullOrEmpty(vehicleName);
			}
		}
		return false;
	}

	public static RouletteController GetOrCreateInstance()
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
		_Instance = new RouletteController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RouletteController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
