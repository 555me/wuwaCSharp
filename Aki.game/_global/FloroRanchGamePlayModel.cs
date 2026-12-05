using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.FloroRanch;
using CSharpScript.Game.Ui;

[Model(0)]
public class FloroRanchGamePlayModel : ModelBase
{
	public int ActivityId;

	public int SubInstanceId;

	public List<int> Races = new List<int>();

	public int SkillId;

	private FloroRanchActivityData? CurrentActivityData;

	public bool IsOver;

	public int CurStage;

	public int RemindDay;

	public long StageTarget;

	public int StageDayCount;

	public int TotalDayCount;

	public int EnableToyCount;

	private long LastDayIncome;

	private bool InGamePlay;

	public bool IsEndlessMode;

	public FloroRanchCurrencyData CoinData = new FloroRanchCurrencyData(ECurrencyType.Coin);

	public FloroRanchCurrencyData DiamondData = new FloroRanchCurrencyData(ECurrencyType.Diamond);

	private int OwnCardEntityCountInternal;

	public bool ShowEntityDebugInfo = true;

	private readonly List<FloroRanchEntityBase> TerrainEntityList = new List<FloroRanchEntityBase>();

	private readonly List<FloroRanchEntityBase> CardEntityList = new List<FloroRanchEntityBase>();

	private readonly List<FloroRanchEntityBase> ToyEntityList = new List<FloroRanchEntityBase>();

	public FloroRanchEntityBase? DungeonEntity;

	public FloroRanchEntityBase? RoleEntity;

	private readonly Dictionary<int, FloroRanchEntityBase> EntityMap = new Dictionary<int, FloroRanchEntityBase>();

	private readonly List<FloroRanchEntityBase> LastIncomeEntityList = new List<FloroRanchEntityBase>();

	private List<FloroRanchPlayTask> TaskList = new List<FloroRanchPlayTask>();

	private FloroRanchStageFsm? FloroRanchFsm;

	private readonly List<int> OpenViewStack = new List<int>();

	public List<string> ActionInfoList = new List<string>();

	public bool NeedReStart;

	public bool NeedSettle;

	public bool IsPause;

	public bool IsExit;

	public TimerSystemInstance FloroRanchTimerSystem = new TimerSystemInstance();

	private TimerHandle? TimerHandle;

	private int TimeDilation = 1;

	private bool IsSkipInternal;

	private static FloroRanchGamePlayModel? _Instance;

	public bool IsInGamePlay => InGamePlay;

	public int OwnCardEntityCount => OwnCardEntityCountInternal;

	public bool IsSkip
	{
		get
		{
			return IsSkipInternal;
		}
		set
		{
			IsSkipInternal = value;
		}
	}

	public static FloroRanchGamePlayModel Instance => _Instance;

	public void SetCurrentActivityData(FloroRanchActivityData data)
	{
		CurrentActivityData = data;
	}

	public FloroRanchActivityData? GetCurrentActivityData()
	{
		if (CurrentActivityData == null)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "FloroRanch获取当前活动数据失败：当前活动数据为空", default(ReadOnlySpan<(string, object)>));
		}
		return CurrentActivityData;
	}

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		return true;
	}

	public void InitGame(int activityId, List<int> races, int skillId, bool isOver)
	{
		ActivityId = activityId;
		Races = races;
		SkillId = skillId;
		IsOver = isOver;
	}

	public void EnterGame(FloroRanchStartPlayResponse gameData)
	{
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ConnectBan");
			return;
		}
		if (InGamePlay)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanch进入游戏失败：游戏已经开始", default(ReadOnlySpan<(string, object)>));
			return;
		}
		InitData(gameData.PlayInfo);
		RefreshDailyTaskData(new List<FloroRanchPlayTask>((IEnumerable<FloroRanchPlayTask>)gameData.Task));
		InitTimerSystem();
		InitStateMachine();
		ChangeState(EFloroRanchStageStateType.GameStart);
	}

	public void InitStateMachine()
	{
		FloroRanchFsm = new FloroRanchStageFsm();
		FloroRanchFsm.Init();
	}

	public bool CanFsmInsertSkillTask()
	{
		if (FloroRanchFsm.GetCurrentStateType() != EFloroRanchStageStateType.DailyInStage)
		{
			return false;
		}
		FloroRanchStateBase currentState = FloroRanchFsm.GetCurrentState();
		if (currentState == null || !(currentState is FloroRanchDailyInStageState))
		{
			return false;
		}
		return !((FloroRanchDailyInStageState)currentState).IsExecutingTask();
	}

	public void ChangeState(EFloroRanchStageStateType state)
	{
		FloroRanchFsm.ChangeState(state);
	}

	public void PauseGame()
	{
		if (!InGamePlay)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanch暂停游戏失败：游戏未开始", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (IsPause)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanch暂停游戏失败：游戏已经暂停", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IsPause = true;
		foreach (FloroRanchEntityBase showCardEntity in GetShowCardEntityList())
		{
			showCardEntity.GetUiItemComponent().Pause();
		}
		RoleEntity?.GetUiItemComponent().Pause();
		FloroRanchEntityActionSystem.Pause();
	}

	public void ResumeGame()
	{
		if (!InGamePlay)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanch恢复游戏失败：游戏未开始", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!IsPause)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanch恢复游戏失败：游戏未暂停", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IsPause = false;
		foreach (FloroRanchEntityBase showCardEntity in GetShowCardEntityList())
		{
			showCardEntity.GetUiItemComponent().Resume();
		}
		RoleEntity?.GetUiItemComponent().Resume();
		FloroRanchEntityActionSystem.Resume();
	}

	public void ExitGame(bool needSettle)
	{
		if (!InGamePlay)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanch退出游戏失败：游戏未开始", default(ReadOnlySpan<(string, object)>));
			return;
		}
		NeedSettle = needSettle;
		if (!needSettle)
		{
			CurrentActivityData?.SetSavedStage(CurStage);
		}
		IsExit = true;
		ChangeState(EFloroRanchStageStateType.GameExit);
	}

	public void ReStartGame()
	{
		if (!InGamePlay)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanch退出游戏失败：游戏未开始", default(ReadOnlySpan<(string, object)>));
			return;
		}
		NeedReStart = true;
		IsExit = true;
		ChangeState(EFloroRanchStageStateType.GameExit);
	}

	public void GameEnd()
	{
		if (!InGamePlay)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanch退出游戏失败：游戏未开始", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ClearTimerSystem();
		ExitAllEntity();
		ClearData();
		CloseAllRecordView();
	}

	public void InitData(FloroRanchPlayInfo gameData)
	{
		InGamePlay = true;
		RefreshBasicData(gameData);
		InitEntityData(gameData);
	}

	public void RefreshBasicData(FloroRanchPlayInfo gameData)
	{
		SubInstanceId = gameData.SubInsId;
		CurStage = gameData.Stage;
		CoinData.SetTotal(gameData.TotalCoin);
		CoinData.SetAmount(gameData.CurCoin);
		DiamondData.SetTotal(gameData.TotalDiamond);
		DiamondData.SetAmount(gameData.CurDiamond);
		StageTarget = gameData.StageTributeCount;
		EnableToyCount = gameData.EnableToy;
		IsEndlessMode = gameData.IsUnLimited;
		StageDayCount = gameData.CurStageDayNum;
		TotalDayCount = gameData.TotalDay;
		RemindDay = gameData.RemainDay;
		ActionInfoList.Clear();
	}

	public void InitEntityData(FloroRanchPlayInfo gameData)
	{
		EntityMap.Clear();
		TerrainEntityList.Clear();
		CardEntityList.Clear();
		ToyEntityList.Clear();
		AddEntityList(new List<FloroRanchPlayUnit>((IEnumerable<FloroRanchPlayUnit>)gameData.Terrains));
		AddEntityList(new List<FloroRanchPlayUnit>((IEnumerable<FloroRanchPlayUnit>)gameData.PhantomList));
		AddEntityList(new List<FloroRanchPlayUnit>((IEnumerable<FloroRanchPlayUnit>)gameData.ToyList));
		if (gameData.Dungeon != null)
		{
			DungeonEntity = FloroRanchEntityCreateSystem.CreateFloroRanchEntity(gameData.Dungeon);
			EntityMap[DungeonEntity.EntityId] = DungeonEntity;
		}
		if (gameData.Role != null)
		{
			RoleEntity = FloroRanchEntityCreateSystem.CreateFloroRanchEntity(gameData.Role);
			EntityMap[RoleEntity.EntityId] = RoleEntity;
		}
	}

	public void OnDayStart(FloroRanchDayStart data)
	{
		CurStage = data.CurStage;
		IsEndlessMode = data.IsUnlimited;
		TotalDayCount = data.TotalDay;
		RemindDay = data.RemainDay;
	}

	public void OnStageStart(FloroRanchStageStart data)
	{
		StageTarget = data.Target;
		StageDayCount = data.DayCount;
		EventSystem.Instance.Emit(EEventName.OnFloroRanchStageInfoRefresh);
	}

	public void AddEntityList(List<FloroRanchPlayUnit> entityDataList)
	{
		foreach (FloroRanchPlayUnit entityData in entityDataList)
		{
			AddEntity(entityData);
		}
	}

	public FloroRanchEntityBase? AddEntity(FloroRanchPlayUnit entityData)
	{
		if (EntityMap.ContainsKey(entityData.PlayIncId))
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanch实体Id重复", new ReadOnlySpan<(string, object)>(("entityId", (object)entityData.PlayIncId)));
			return null;
		}
		FloroRanchEntityBase floroRanchEntityBase = FloroRanchEntityCreateSystem.CreateFloroRanchEntity(entityData);
		EntityMap[floroRanchEntityBase.EntityId] = floroRanchEntityBase;
		AddEntityByType(floroRanchEntityBase.EntityType, floroRanchEntityBase);
		if (floroRanchEntityBase.EntityType == EFloroRanchEntityType.Card)
		{
			int ownCardEntityCount = OwnCardEntityCountInternal + 1;
			SetOwnCardEntityCount(ownCardEntityCount);
		}
		return floroRanchEntityBase;
	}

	public void RefreshEntityList(IEnumerable<FloroRanchPlayUnit> entityDataList)
	{
		foreach (FloroRanchPlayUnit entityData in entityDataList)
		{
			GetEntity(entityData.PlayIncId).RefreshEntityData(entityData);
		}
	}

	public void RefreshRemoveEntityList(List<int> entityList)
	{
		foreach (int entity in entityList)
		{
			GetEntity(entity).CheckGetComponent<FloroRanchEntityDataComponent>().Remove();
		}
	}

	public bool CheckEntityIsExist(int entityId)
	{
		return EntityMap.ContainsKey(entityId);
	}

	public FloroRanchEntityBase? GetEntity(int entityId)
	{
		if (entityId <= 0)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanch获取实体数据失败：实体Id错误", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
		}
		if (!EntityMap.ContainsKey(entityId))
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanch获取实体数据失败：实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			return null;
		}
		EntityMap.TryGetValue(entityId, out FloroRanchEntityBase value);
		return value;
	}

	public void RemoveOwnEntityData(FloroRanchEntityBase entity)
	{
		FloroRanchEntityDataComponent floroRanchEntityDataComponent = entity.CheckGetComponent<FloroRanchEntityDataComponent>();
		if (!floroRanchEntityDataComponent.IsValid)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "FloroRanch移除实体数据失败：实体重复移除", new ReadOnlySpan<(string, object)>(("entityId", (object)entity.EntityId)));
			return;
		}
		floroRanchEntityDataComponent.Remove();
		if (RemoveEntityByType(entity.EntityType, entity) && entity.EntityType == EFloroRanchEntityType.Card)
		{
			int ownCardEntityCount = OwnCardEntityCountInternal - 1;
			SetOwnCardEntityCount(ownCardEntityCount);
		}
	}

	public void ClearRemoveEntity()
	{
		foreach (int item in new List<int>(EntityMap.Keys))
		{
			FloroRanchEntityBase floroRanchEntityBase = EntityMap[item];
			if (!floroRanchEntityBase.CheckGetComponent<FloroRanchEntityDataComponent>().IsValid)
			{
				EntityMap.Remove(floroRanchEntityBase.EntityId);
			}
		}
	}

	public void OnShopItemPurchased(FloroRanchPlayShopBuyResponse data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		OnCurrencyChange(data.CurCoin, data.CurDiamond);
		FloroRanchPlayShopBuyType type = data.Type;
		switch ((int)type)
		{
		case 0:
			FloroRanchEntityActionSystem.AddEntity(data.Card.NewPhantom);
			break;
		case 1:
		{
			FloroRanchPlayShopBuyCardGroup cardGroup = data.CardGroup;
			OpenAndRecordView(EUiViewName.FloroRanchCardGroupSelectView, new List<int>((IEnumerable<int>)cardGroup.CardIds));
			break;
		}
		case 2:
		{
			FloroRanchPlayUnit newToy = data.Toy.NewToy;
			if (CheckEntityIsExist(newToy.PlayIncId))
			{
				GetEntity(newToy.PlayIncId).RefreshEntityData(newToy);
			}
			else
			{
				FloroRanchEntityActionSystem.AddEntity(newToy);
			}
			break;
		}
		}
	}

	public void OnTributeResult(FloroRanchPlayTributeResponse data)
	{
		RemindDay = data.RemainDay;
		CurStage = data.CurStage;
		EventSystem.Instance.Emit(EEventName.OnFloroRanchStageInfoRefresh);
		long curCoin = data.CurCoin;
		long curDiamond = data.CurDiamond;
		OnCurrencyChange(curCoin, curDiamond);
	}

	public void OnCurrencyChange(long coinAmount, long diamondAmount)
	{
		CoinData.SetAmount(coinAmount);
		DiamondData.SetAmount(diamondAmount);
		GetGamePlayView().RefreshCurrencyInfo();
	}

	public void OpenAndRecordView(EUiViewName viewName, object? param = null, Action? callback = null)
	{
		UiManager.Instance.OpenView(viewName, param, (bool isSuccess, int viewId) =>
		{
			if (!isSuccess)
			{
				Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanch打开界面失败", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
			}
			else
			{
				FloroRanchGamePlayView? gamePlayView = GetGamePlayView();
				UiViewBase view = UiManager.Instance.GetView(viewId);
				gamePlayView.AddChild(view);
				OpenViewStack.Add(viewId);
				callback?.Invoke();
			}
		});
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		int count = OpenViewStack.Count;
		if (count > 0 && OpenViewStack[count - 1] == viewId)
		{
			OpenViewStack.RemoveAt(count - 1);
		}
	}

	public void ShowRecordView()
	{
		foreach (int item in OpenViewStack)
		{
			UiManager.Instance.GetView(item)?.SetActive(visibility: true);
		}
		GetGamePlayView().SetShowButtonActive(bActive: false);
	}

	public void HideRecordView()
	{
		foreach (int item in OpenViewStack)
		{
			UiManager.Instance.GetView(item)?.SetActive(visibility: false);
		}
		GetGamePlayView().SetShowButtonActive(bActive: true);
	}

	public void CloseAllRecordView()
	{
		foreach (int item in OpenViewStack)
		{
			UiManager.Instance.CloseViewById(item);
		}
		OpenViewStack.Clear();
	}

	public void SetOwnCardEntityCount(int count)
	{
		OwnCardEntityCountInternal = count;
		EventSystem.Instance.Emit(EEventName.OnFloroRanchCardEntityCountChange);
	}

	public void ExitAllEntity()
	{
		foreach (FloroRanchEntityBase value in EntityMap.Values)
		{
			value.GetUiItemComponent()?.Exit();
		}
	}

	public void ClearData()
	{
		InGamePlay = false;
		ActivityId = 0;
		SubInstanceId = 0;
		Races.Clear();
		SkillId = 0;
		CurStage = 0;
		RemindDay = 0;
		TerrainEntityList.Clear();
		CardEntityList.Clear();
		ToyEntityList.Clear();
		DungeonEntity = null;
		RoleEntity = null;
		TaskList.Clear();
		FloroRanchFsm = null;
		IsPause = false;
		OpenViewStack.Clear();
		LastDayIncome = 0L;
		LastIncomeEntityList.Clear();
		OwnCardEntityCountInternal = 0;
		NeedReStart = false;
		IsExit = false;
		CurrentActivityData = null;
		ActionInfoList.Clear();
		EntityMap.Clear();
	}

	public void RefreshDailyTaskData(List<FloroRanchPlayTask> taskList)
	{
		TaskList = taskList;
	}

	public List<FloroRanchPlayTask> GetDailyTaskList()
	{
		List<FloroRanchPlayTask> result = new List<FloroRanchPlayTask>(TaskList);
		TaskList.Clear();
		return result;
	}

	private void AddEntityByType(EFloroRanchEntityType type, FloroRanchEntityBase entity)
	{
		switch (type)
		{
		case EFloroRanchEntityType.Terrain:
			TerrainEntityList.Add(entity);
			break;
		case EFloroRanchEntityType.Card:
			CardEntityList.Add(entity);
			break;
		case EFloroRanchEntityType.Toy:
			ToyEntityList.Add(entity);
			break;
		case EFloroRanchEntityType.Dungeon:
			if (DungeonEntity == null)
			{
				DungeonEntity = entity;
			}
			else
			{
				Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "FloroRanch添加实体失败：DungeonEntity已存在 不可重复添加", new ReadOnlySpan<(string, object)>(("entityId", (object)entity.EntityId)));
			}
			break;
		case EFloroRanchEntityType.Role:
			if (RoleEntity == null)
			{
				RoleEntity = entity;
			}
			else
			{
				Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "FloroRanch添加实体失败：RoleEntity已存在 不可重复添加", new ReadOnlySpan<(string, object)>(("entityId", (object)entity.EntityId)));
			}
			break;
		default:
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "FloroRanch添加实体失败：EntityType错误", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			break;
		}
	}

	private bool RemoveEntityByType(EFloroRanchEntityType type, FloroRanchEntityBase entity)
	{
		int num = -1;
		switch (type)
		{
		case EFloroRanchEntityType.Terrain:
			num = TerrainEntityList.IndexOf(entity);
			if (num != -1)
			{
				TerrainEntityList.RemoveAt(num);
			}
			break;
		case EFloroRanchEntityType.Card:
			num = CardEntityList.IndexOf(entity);
			if (num != -1)
			{
				CardEntityList.RemoveAt(num);
			}
			break;
		case EFloroRanchEntityType.Toy:
			num = ToyEntityList.IndexOf(entity);
			if (num != -1)
			{
				ToyEntityList.RemoveAt(num);
			}
			break;
		case EFloroRanchEntityType.Dungeon:
			DungeonEntity = null;
			break;
		case EFloroRanchEntityType.Role:
			RoleEntity = null;
			break;
		default:
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "RemoveEntityByType失败：EntityType错误", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			break;
		}
		bool flag = num != -1;
		if (!flag)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "RemoveEntityByType失败：实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)entity.EntityId)));
		}
		return flag;
	}

	public List<FloroRanchEntityBase> GetShowCardEntityList()
	{
		List<FloroRanchEntityBase> list = new List<FloroRanchEntityBase>();
		foreach (FloroRanchEntityBase cardEntity in CardEntityList)
		{
			FloroRanchEntityDataComponent floroRanchEntityDataComponent = cardEntity.CheckGetComponent<FloroRanchEntityDataComponent>();
			if (floroRanchEntityDataComponent.IsValid && floroRanchEntityDataComponent.Point != -1)
			{
				list.Add(cardEntity);
			}
		}
		return list;
	}

	public List<FloroRanchEntityBase> GetShowToyEntityList()
	{
		List<FloroRanchEntityBase> list = new List<FloroRanchEntityBase>();
		foreach (FloroRanchEntityBase toyEntity in ToyEntityList)
		{
			FloroRanchEntityDataComponent floroRanchEntityDataComponent = toyEntity.CheckGetComponent<FloroRanchEntityDataComponent>();
			if (floroRanchEntityDataComponent.IsValid && floroRanchEntityDataComponent.Point != -1)
			{
				list.Add(toyEntity);
			}
		}
		return list;
	}

	public int GetCurToyCount()
	{
		return GetShowToyEntityList().Count;
	}

	public List<FloroRanchEntityBase> GetShowTerrainEntityList()
	{
		List<FloroRanchEntityBase> list = new List<FloroRanchEntityBase>();
		foreach (FloroRanchEntityBase terrainEntity in TerrainEntityList)
		{
			FloroRanchEntityDataComponent floroRanchEntityDataComponent = terrainEntity.CheckGetComponent<FloroRanchEntityDataComponent>();
			if (floroRanchEntityDataComponent.IsValid && floroRanchEntityDataComponent.Point != -1)
			{
				list.Add(terrainEntity);
			}
		}
		return list;
	}

	public FloroRanchEntityBase? GetCardEntityByPoint(int point)
	{
		foreach (FloroRanchEntityBase cardEntity in CardEntityList)
		{
			FloroRanchEntityDataComponent floroRanchEntityDataComponent = cardEntity.CheckGetComponent<FloroRanchEntityDataComponent>();
			if (floroRanchEntityDataComponent.IsValid && floroRanchEntityDataComponent.Point == point)
			{
				return cardEntity;
			}
		}
		return null;
	}

	public FloroRanchEntityBase? GetTerrainEntityByPoint(int point)
	{
		foreach (FloroRanchEntityBase terrainEntity in TerrainEntityList)
		{
			FloroRanchEntityDataComponent floroRanchEntityDataComponent = terrainEntity.CheckGetComponent<FloroRanchEntityDataComponent>();
			if (floroRanchEntityDataComponent.IsValid && floroRanchEntityDataComponent.Point == point)
			{
				return terrainEntity;
			}
		}
		return null;
	}

	public FloroRanchEntityBase? GetToyEntityByPoint(int point)
	{
		foreach (FloroRanchEntityBase toyEntity in ToyEntityList)
		{
			FloroRanchEntityDataComponent floroRanchEntityDataComponent = toyEntity.CheckGetComponent<FloroRanchEntityDataComponent>();
			if (floroRanchEntityDataComponent.IsValid && floroRanchEntityDataComponent.Point == point)
			{
				return toyEntity;
			}
		}
		return null;
	}

	public void ClearLastDayIncome()
	{
		LastDayIncome = 0L;
		foreach (FloroRanchEntityBase value in EntityMap.Values)
		{
			value.CheckGetComponent<FloroRanchEntityDataComponent>().Income = 0L;
		}
	}

	public void RefreshLastIncomeEntityList()
	{
		LastIncomeEntityList.Clear();
		foreach (FloroRanchEntityBase value3 in EntityMap.Values)
		{
			LastIncomeEntityList.Add(value3);
		}
		LastIncomeEntityList.Sort((FloroRanchEntityBase a, FloroRanchEntityBase b) =>
		{
			FloroRanchEntityDataComponent floroRanchEntityDataComponent = a.CheckGetComponent<FloroRanchEntityDataComponent>();
			FloroRanchEntityDataComponent floroRanchEntityDataComponent2 = b.CheckGetComponent<FloroRanchEntityDataComponent>();
			if (floroRanchEntityDataComponent2.Income != floroRanchEntityDataComponent.Income)
			{
				return floroRanchEntityDataComponent2.Income.CompareTo(floroRanchEntityDataComponent.Income);
			}
			bool isValid = floroRanchEntityDataComponent.IsValid;
			bool isValid2 = floroRanchEntityDataComponent2.IsValid;
			if (isValid != isValid2)
			{
				if (!isValid2)
				{
					return -1;
				}
				return 1;
			}
			int num = (FloroRanchDefine.EntityTypePriority.TryGetValue((int)floroRanchEntityDataComponent.EntityType, out var value) ? value : 0);
			int num2 = (FloroRanchDefine.EntityTypePriority.TryGetValue((int)floroRanchEntityDataComponent2.EntityType, out var value2) ? value2 : 0);
			if (num2 != num)
			{
				return num - num2;
			}
			int race = a.GetRace();
			int race2 = b.GetRace();
			if (race != race2)
			{
				return race - race2;
			}
			int rarity = a.GetRarity();
			int rarity2 = b.GetRarity();
			return (rarity != rarity2) ? (rarity2 - rarity) : (floroRanchEntityDataComponent.EntityId - floroRanchEntityDataComponent2.EntityId);
		});
	}

	public List<IFloroRanchDetailData> GetLastIncomeEntityList(FloroRanchFilterType filterType, bool isAscending, bool isShowNotPresentCard)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		List<FloroRanchEntityBase> lastIncomeEntityList = LastIncomeEntityList;
		lastIncomeEntityList = lastIncomeEntityList.FindAll((FloroRanchEntityBase entity) =>
		{
			EFloroRanchEntityType entityType = entity.EntityType;
			if (!CheckEntityTypeIsVisible(entityType))
			{
				return false;
			}
			int point = entity.GetPoint();
			if (!isShowNotPresentCard && point == -1)
			{
				return false;
			}
			return filterType.FilterTypeId < 0 || filterType.FilterTypeId == (int)entityType;
		});
		List<IFloroRanchDetailData> list = new List<IFloroRanchDetailData>();
		for (int num = 0; num < lastIncomeEntityList.Count; num++)
		{
			list.Add(new FloroRanchDetailData
			{
				EntityData = lastIncomeEntityList[num],
				Rank = num + 1
			});
		}
		if (!isAscending)
		{
			list.Reverse();
		}
		return list;
	}

	public long GetLastDayIncome()
	{
		return LastDayIncome;
	}

	public void AddLastDayIncome(long income)
	{
		LastDayIncome += income;
	}

	public void SetStageTarget(long target)
	{
		StageTarget = target;
	}

	public long GetStageTarget()
	{
		return StageTarget;
	}

	public FloroRanchGamePlayView? GetGamePlayView()
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.FloroRanchGamePlayView);
		if (viewByName == null)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "GetGamePlayView失败：view不存在", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return viewByName as FloroRanchGamePlayView;
	}

	public bool CheckEntityTypeIsVisible(EFloroRanchEntityType entityType)
	{
		if (entityType != EFloroRanchEntityType.Card && entityType != EFloroRanchEntityType.Toy)
		{
			return entityType == EFloroRanchEntityType.Terrain;
		}
		return true;
	}

	private void InitTimerSystem()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		if (TimerHandle != null)
		{
			ClearTimerHandle();
		}
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTick, 20f, 1f, (Stat)null, (string)null, true);
		TimeDilation = 1;
		IsSkipInternal = false;
	}

	private void OnTick(float deltaTime)
	{
		if (!IsPause)
		{
			FloroRanchTimerSystem.Tick((double)(deltaTime * (float)TimeDilation));
		}
	}

	private void ClearTimerSystem()
	{
		ClearTimerHandle();
		TimeDilation = 1;
		IsSkipInternal = false;
		FloroRanchTimerSystem.Clear();
	}

	private void ClearTimerHandle()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	public void SetTimeDilation(int dilation)
	{
		TimeDilation = dilation;
	}

	public int GetTimeDilation()
	{
		return TimeDilation;
	}

	public float GetPopupRewardStayTime()
	{
		if (!FloroRanchDefine.FloroRanchSpeedTimeMap.ContainsKey(TimeDilation))
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "GetPopupRewardStayTime失败：TimeDilation错误", new ReadOnlySpan<(string, object)>(("TimeDilation", (object)TimeDilation)));
			return 500f;
		}
		return FloroRanchDefine.FloroRanchSpeedTimeMap[TimeDilation].PopupRewardStayTime;
	}

	public float GetPopupRewardWaitTime()
	{
		if (!FloroRanchDefine.FloroRanchSpeedTimeMap.ContainsKey(TimeDilation))
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "GetPopupRewardWaitTime失败：TimeDilation错误", new ReadOnlySpan<(string, object)>(("TimeDilation", (object)TimeDilation)));
			return 200f;
		}
		return FloroRanchDefine.FloroRanchSpeedTimeMap[TimeDilation].PopupRewardWaitTime;
	}

	public float GetBezierCurveTime()
	{
		if (!FloroRanchDefine.FloroRanchSpeedTimeMap.ContainsKey(TimeDilation))
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "GetBezierCurveTime失败：TimeDilation错误", new ReadOnlySpan<(string, object)>(("TimeDilation", (object)TimeDilation)));
			return 500f;
		}
		return FloroRanchDefine.FloroRanchSpeedTimeMap[TimeDilation].BezierCurveTime;
	}

	public float GetWageSettleWaitTime()
	{
		if (!FloroRanchDefine.FloroRanchSpeedTimeMap.ContainsKey(TimeDilation))
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "GetWageSettleWaitTime失败：TimeDilation错误", new ReadOnlySpan<(string, object)>(("TimeDilation", (object)TimeDilation)));
			return 2500f;
		}
		return FloroRanchDefine.FloroRanchSpeedTimeMap[TimeDilation].WageSettleWaitTime;
	}

	public static FloroRanchGamePlayModel GetOrCreateInstance()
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
		_Instance = new FloroRanchGamePlayModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FloroRanchGamePlayModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public FloroRanchGamePlayModel()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
	}
}
