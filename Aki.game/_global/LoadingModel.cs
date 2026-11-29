using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Ui;

public class LoadingModel : ModelBase
{
	public EScreenEffectType? ScreenEffect;

	public int TargetTeleportId;

	private int TipsTimeInternal;

	private int LastInstanceIdInternal;

	private bool IsShowUidViewInternal = true;

	private bool IsLoadingInternal;

	public int Speed;

	public int SpeedRate = 1;

	public Queue<(int Progress, Action reachHandle)> ReachHandleQueue = new Queue<(int, Action)>(4);

	public float CurrentProgress;

	public int NextProgress;

	private bool IsLoadingViewInternal;

	private bool IsLoginToWorld;

	private string? LoadingTexturePathInternal;

	public string? LoadingTexturePathOverride;

	private string? LoadingTitleInternal;

	private string? LoadingTipsInternal;

	private readonly ISpecialCustomLoadingTypeChecker[] SpecialCustomLoadingCheckers = new ISpecialCustomLoadingTypeChecker[3]
	{
		new HonamiStoryLoadingChecker(),
		new LordGymLoadingChecker(),
		new RecallInstanceLoadingChecker()
	};

	private IList<LoadingAreaConfig>? LoadingAreaConfig;

	private Nullable RoleLoadingConfig;

	private Nullable SpecifiedLoadingConfig;

	private Nullable CustomLoadingViewType;

	private ESpecialCustomLoadingType CurSpecialCustomLoadingType = ESpecialCustomLoadingType.HonamiStory;

	private ISpecialCustomLoadingData? CurSpecialCustomLoadingData;

	private static LoadingModel? _Instance;

	public int TipTime
	{
		get
		{
			if (TipsTimeInternal == 0)
			{
				TipsTimeInternal = LoadingConfig.Instance.GetLoadingTipsTime();
			}
			return TipsTimeInternal;
		}
	}

	public bool IsShowUidView
	{
		get
		{
			return IsShowUidViewInternal;
		}
		set
		{
			if (value != IsShowUidViewInternal)
			{
				IsShowUidViewInternal = value;
				LoadingController.Instance.UpdateUidViewShow();
			}
		}
	}

	public int LastInstanceId
	{
		get
		{
			return LastInstanceIdInternal;
		}
		set
		{
			LastInstanceIdInternal = value;
		}
	}

	public bool IsLoading => IsLoadingInternal;

	public bool IsLoadingView => IsLoadingViewInternal;

	public Nullable RoleLoading => RoleLoadingConfig;

	public static LoadingModel Instance => _Instance;

	public void SetIsLoading(bool isLoading)
	{
		if (IsLoadingInternal != isLoading)
		{
			IsLoadingInternal = isLoading;
			if (isLoading)
			{
				EventSystem.Instance.Emit(EEventName.OnStartLoadingState);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnFinishLoadingState);
			}
		}
	}

	public void SetIsLoadingView(bool isLoadingView)
	{
		if (IsLoadingViewInternal != isLoadingView)
		{
			IsLoadingViewInternal = isLoadingView;
			if (isLoadingView)
			{
				EventSystem.Instance.Emit(EEventName.OnOpenLoadingView);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnCloseLoadingView);
			}
		}
	}

	public void SetIsLoginToWorld(bool isLoginToWorld)
	{
		IsLoginToWorld = isLoginToWorld;
	}

	public bool GetIsLoginToWorld()
	{
		bool isLoginToWorld = IsLoginToWorld;
		IsLoginToWorld = false;
		return isLoginToWorld;
	}

	public void SetLoadingTexturePath(string loadingPath)
	{
		LoadingTexturePathInternal = loadingPath;
	}

	public string? GetLoadingTexturePath()
	{
		return LoadingTexturePathInternal;
	}

	public void SetLoadingTitle(string loadingTitle)
	{
		LoadingTitleInternal = loadingTitle;
	}

	public string? GetLoadingTitle()
	{
		return LoadingTitleInternal;
	}

	public void SetLoadingTips(string loadingTips)
	{
		LoadingTipsInternal = loadingTips;
	}

	public string? GetLoadingTips()
	{
		return LoadingTipsInternal;
	}

	public EUiViewName GetOpenLoadingViewName()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (CustomLoadingViewType.HasValue && (int)CustomLoadingViewType.Value == 0)
		{
			return EUiViewName.CyberpunkLoadingView;
		}
		if (RoleLoadingConfig.HasValue)
		{
			return EUiViewName.RoleLoadingView;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		EUiViewName? loadingViewNameByInstanceId = GetLoadingViewNameByInstanceId(instanceId, isEnter: true);
		if (loadingViewNameByInstanceId.HasValue)
		{
			return loadingViewNameByInstanceId.Value;
		}
		EUiViewName? loadingViewNameByInstanceId2 = GetLoadingViewNameByInstanceId(LastInstanceId, isEnter: false);
		if (loadingViewNameByInstanceId2.HasValue)
		{
			return loadingViewNameByInstanceId2.Value;
		}
		return EUiViewName.LoadingView;
	}

	private EUiViewName? GetLoadingViewNameByInstanceId(int instanceId, bool isEnter)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (instanceId <= 0)
		{
			return null;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return null;
		}
		EUiViewName? loadingViewNameBySpecialCustomType = GetLoadingViewNameBySpecialCustomType(instanceId);
		if (loadingViewNameBySpecialCustomType.HasValue)
		{
			return loadingViewNameBySpecialCustomType;
		}
		InstanceDungeon value = config.Value;
		int instSubType = value.InstSubType;
		LoadingDefine.IDungeonLoadingData valueOrDefault = LoadingDefine.dungeonToLoadingViewMap.GetValueOrDefault((EDungeonSubType)instSubType);
		if (valueOrDefault == null)
		{
			return null;
		}
		if (!isEnter && valueOrDefault.IgnoreExitLoading.HasValue && valueOrDefault.IgnoreExitLoading.Value)
		{
			return null;
		}
		if (valueOrDefault.Filter != null && !valueOrDefault.Filter(instanceId))
		{
			return null;
		}
		if (!valueOrDefault.WorldSubType.HasValue)
		{
			return valueOrDefault.View;
		}
		EWorldDungeonSubType value2 = valueOrDefault.WorldSubType.Value;
		value = config.Value;
		if (value2 == (EWorldDungeonSubType)value.WorldDungeonSubType)
		{
			return valueOrDefault.View;
		}
		return null;
	}

	private EUiViewName? GetLoadingViewNameBySpecialCustomType(int instanceId)
	{
		ISpecialCustomLoadingTypeChecker[] specialCustomLoadingCheckers = SpecialCustomLoadingCheckers;
		foreach (ISpecialCustomLoadingTypeChecker specialCustomLoadingTypeChecker in specialCustomLoadingCheckers)
		{
			if (specialCustomLoadingTypeChecker.CanHandle(instanceId))
			{
				return specialCustomLoadingTypeChecker.GetLoadingViewName(instanceId);
			}
		}
		return null;
	}

	public void SetLoadingConfig(IList<LoadingAreaConfig> loadingConfig)
	{
		LoadingAreaConfig = loadingConfig;
	}

	public List<int>? GetLoadingConfigId()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		if (LoadingAreaConfig != null)
		{
			if (LoadingAreaConfig.Count <= 0)
			{
				LoadingAreaConfig = null;
				return null;
			}
			List<int> list = new List<int>();
			foreach (LoadingAreaConfig item in LoadingAreaConfig)
			{
				LoadingAreaConfig val = new LoadingAreaConfig(item);
				double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
				long beginTime = val.BeginTime;
				long endTime = val.EndTime;
				if (serverTimeStamp >= (double)beginTime && serverTimeStamp <= (double)endTime)
				{
					list.Add(val.Id);
				}
			}
			LoadingAreaConfig = null;
			return list;
		}
		return null;
	}

	public void SetRoleLoadingConfig(int? id)
	{
		if (id.HasValue)
		{
			RoleLoadingConfig = ConfigCharacterDisplayStyleById.GetConfig(id.Value, true);
		}
	}

	public void ClearRoleLoadingInfo()
	{
		RoleLoadingConfig = null;
	}

	public void SetSpecifiedLoadingConfigId(int? id)
	{
		if (id.HasValue)
		{
			Nullable levelAreaById = LoadingConfig.Instance.GetLevelAreaById(id.Value);
			if (levelAreaById.HasValue)
			{
				SpecifiedLoadingConfig = levelAreaById;
			}
		}
	}

	public Nullable GetSpecifiedLoadingConfig()
	{
		return SpecifiedLoadingConfig;
	}

	public void ClearSpecifiedLoadingConfig()
	{
		SpecifiedLoadingConfig = null;
	}

	public void SetCustomLoadingViewType(Nullable type)
	{
		CustomLoadingViewType = type;
	}

	public Nullable GetCustomLoadingViewType()
	{
		return CustomLoadingViewType;
	}

	public void SetSpecialCustomLoadingInfo(TransitionWithSpecialCustomLoadingPb loadingPb)
	{
		HonamiStoryCustomLoadingPb honamiStoryCustomLoadingPb = loadingPb.HonamiStoryCustomLoadingPb;
		if (honamiStoryCustomLoadingPb != null)
		{
			HonamiStoryLoadingDataImpl mainTaskLoadingData = new HonamiStoryLoadingDataImpl
			{
				LoadingId = honamiStoryCustomLoadingPb.LoadingId
			};
			HonamiStoryModel.Instance.SetMainTaskLoadingData(mainTaskLoadingData);
		}
	}

	public void SetSpecialCustomLoadingInfoByConfig(ITeleportTransitionWithSpecialCustomLoading option)
	{
		IHonamiStoryCustomLoading loadingType = option.LoadingType;
		if (loadingType != null)
		{
			HonamiStoryLoadingDataImpl mainTaskLoadingData = new HonamiStoryLoadingDataImpl
			{
				LoadingId = loadingType.LoadingId
			};
			HonamiStoryModel.Instance.SetMainTaskLoadingData(mainTaskLoadingData);
		}
	}

	protected override bool OnClear()
	{
		IsLoadingInternal = false;
		IsLoadingViewInternal = false;
		CustomLoadingViewType = null;
		ReachHandleQueue.Clear();
		return true;
	}

	public static LoadingModel GetOrCreateInstance()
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
		_Instance = new LoadingModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LoadingModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
