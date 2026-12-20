using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

namespace CSharpScript.Game.Module.Weather;

[Model(0)]
public class WeatherModel : ModelBase
{
	private readonly WeatherActor WorldWeatherActor = new WeatherActor();

	private int WeatherId;

	private readonly HashSet<int> UnlockedWeatherSwitchConfigIdSet = new HashSet<int>();

	private Dictionary<int, int>? WeatherIdToWeatherSwitchConfigIdMap;

	private HashSet<int>? ValidAreaIdSet;

	public double LastSwitchTime;

	public bool TimeSwitchConfirmNeedShow = true;

	private ObservatoryModule? ObservatoryModuleInternal;

	private int? TargetWeatherSwitchConfigIdInternal;

	private static WeatherModel? _Instance;

	public int CurrentWeatherId => WeatherId;

	public ObservatoryModule ObservatoryModule
	{
		get
		{
			if (ObservatoryModuleInternal == null)
			{
				ObservatoryModuleInternal = new ObservatoryModule();
			}
			return ObservatoryModuleInternal;
		}
	}

	public int? TargetWeatherSwitchConfigId
	{
		get
		{
			if (TargetWeatherSwitchConfigIdInternal.HasValue)
			{
				int value = TargetWeatherSwitchConfigIdInternal.Value;
				TargetWeatherSwitchConfigIdInternal = null;
				return value;
			}
			return null;
		}
	}

	public static WeatherModel Instance => _Instance;

	public WeatherDefines.EWeatherType GetCurrentWeatherType()
	{
		if (WeatherId == 0)
		{
			return WeatherDefines.EWeatherType.None;
		}
		return WeatherModuleConfig.Instance.GetWeatherType(WeatherId);
	}

	public void SetCurrentWeatherId(int id)
	{
		WeatherId = id;
	}

	public WeatherActor GetWorldWeatherActor()
	{
		return WorldWeatherActor;
	}

	private ServerStorageSet GetClickedWeatherSwitchConfigIdStorage()
	{
		ServerStorageUtil.OverrideLocalListToServerSet(ELocalStoragePlayerKey.WeatherCentralClicked, (EClientStorageSystemIdType)105);
		return ServerStorageModel.Instance.Get((EClientStorageSystemIdType)105) as ServerStorageSet;
	}

	public int GetSwitchConfigIdByWeatherId(int weatherId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (WeatherIdToWeatherSwitchConfigIdMap == null)
		{
			WeatherIdToWeatherSwitchConfigIdMap = new Dictionary<int, int>();
			foreach (WeatherSwitch item in WeatherModuleConfig.Instance.GetWeatherSwitchConfigAll())
			{
				WeatherSwitch current = item;
				foreach (DicIntInt item2 in current.WeatherIter())
				{
					DicIntInt current2 = item2;
					WeatherIdToWeatherSwitchConfigIdMap[current2.Value] = current.Id;
				}
			}
		}
		if (!WeatherIdToWeatherSwitchConfigIdMap.TryGetValue(weatherId, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetCurrentWeatherSwitchConfigId()
	{
		int currentAreaId = AreaModel.Instance.GetCurrentAreaId();
		int levelOneAreaId = AreaConfig.Instance.GetLevelOneAreaId(currentAreaId);
		if (!IsInValidArea(levelOneAreaId))
		{
			return 0;
		}
		return GetSwitchConfigIdByWeatherId(CurrentWeatherId);
	}

	public bool IsInValidArea(int levelOneAreaId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (ValidAreaIdSet == null)
		{
			ValidAreaIdSet = new HashSet<int>();
			foreach (Observatory config in ConfigObservatoryAll.GetConfigList(true))
			{
				Observatory current = config;
				ValidAreaIdSet.Add(current.AreaId);
			}
		}
		return ValidAreaIdSet.Contains(levelOneAreaId);
	}

	public bool IsWeatherBanArea(int weatherSwitchConfigId, int areaId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable weatherSwitchConfig = WeatherModuleConfig.Instance.GetWeatherSwitchConfig(weatherSwitchConfigId);
		if (!weatherSwitchConfig.HasValue)
		{
			return false;
		}
		WeatherSwitch value = weatherSwitchConfig.Value;
		return Array.IndexOf(value.BanAreaList(), areaId) >= 0;
	}

	public bool IsCurrentTimeInValidTime(int id)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		double hour = TimeOfDayModel.Instance.GameTime.Hour;
		WeatherSwitch value = WeatherModuleConfig.Instance.GetWeatherSwitchConfig(id).Value;
		int[] array = value.ValidTime();
		int num = array[0];
		int num2 = array[1];
		if (num <= num2)
		{
			if (hour >= (double)num)
			{
				return hour <= (double)num2;
			}
			return false;
		}
		if (!(hour >= (double)num))
		{
			return hour <= (double)num2;
		}
		return true;
	}

	public int GetAccelerateWeatherTime(int id)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (IsCurrentTimeInValidTime(id))
		{
			return 0;
		}
		int num = (int)TimeOfDayModel.Instance.GameTime.Hour;
		WeatherSwitch value = WeatherModuleConfig.Instance.GetWeatherSwitchConfig(id).Value;
		int num2 = value.ValidTime()[0];
		int num3 = num2 - num;
		if (num3 < 0)
		{
			num3 += 24;
		}
		Log.Instance.Info((ELogModule)165, (ELogAuthor)91, "当前小时:" + num + " 目标小时:" + num2 + " 相差小时数:" + num3, default(ReadOnlySpan<(string, object)>));
		return num3 * 3600;
	}

	public void SetUnlockedWeatherSwitchConfigIdList(IEnumerable<int> list)
	{
		UnlockedWeatherSwitchConfigIdSet.Clear();
		foreach (int item in list)
		{
			UnlockedWeatherSwitchConfigIdSet.Add(item);
		}
		EventSystem.Instance.Emit(EEventName.OnWeatherCentralRedDotUpdate);
	}

	public void AddUnlockedWeatherSwitchConfigId(int id)
	{
		UnlockedWeatherSwitchConfigIdSet.Add(id);
		EventSystem.Instance.Emit(EEventName.OnWeatherCentralRedDotUpdate);
	}

	public bool IsWeatherSwitchConfigUnlocked(int id)
	{
		return UnlockedWeatherSwitchConfigIdSet.Contains(id);
	}

	public bool HasAnyNewWeather()
	{
		int num = UnlockedWeatherSwitchConfigIdSet?.Count ?? 0;
		int num2 = GetClickedWeatherSwitchConfigIdStorage().Size();
		return num > num2;
	}

	public bool IsWeatherClicked(int weatherSwitchConfigId)
	{
		return GetClickedWeatherSwitchConfigIdStorage().Has(weatherSwitchConfigId);
	}

	public void RecordWeatherClicked(int weatherSwitchConfigId)
	{
		GetClickedWeatherSwitchConfigIdStorage().Add(weatherSwitchConfigId);
		EventSystem.Instance.Emit(EEventName.OnWeatherCentralRedDotUpdate);
	}

	public void RecordSwitchTime()
	{
		LastSwitchTime = Time.Instance.WorldTime;
	}

	public int GetRemainCoolDownTime()
	{
		double num = (Time.Instance.WorldTime - LastSwitchTime) * 0.0010000000474974513;
		return (int)Math.Ceiling((double)ConfigCommonParamById.GetIntConfig("WeatherControlCoolDown").Value - num);
	}

	public bool CanSwitchWeather()
	{
		return GetRemainCoolDownTime() <= 0;
	}

	public void SetTargetWeatherSwitchConfigId(int weatherSwitchConfigId)
	{
		TargetWeatherSwitchConfigIdInternal = weatherSwitchConfigId;
	}

	public static WeatherModel GetOrCreateInstance()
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
		_Instance = new WeatherModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeatherModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
