using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal.Data;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal;

public class RegionalTerminalModel : ModelBase
{
	public Dictionary<int, RegionalTerminalGroupData> GroupDataMap = new Dictionary<int, RegionalTerminalGroupData>();

	public Dictionary<int, RegionalTerminalGameplayData> GameplayDataMap = new Dictionary<int, RegionalTerminalGameplayData>();

	private readonly Dictionary<int, List<int>> AreaMapGroupId2GameplayIdList = new Dictionary<int, List<int>>();

	private int CurrentAreaMapGroupIdInternal;

	private readonly Dictionary<int, int> InstanceId2AreaMapGroupId = new Dictionary<int, int>();

	private bool InstanceId2AreaMapGroupIdInit;

	private readonly HashSet<int> UnlockAreaMapGroupId = new HashSet<int>();

	private readonly Dictionary<ETerminalGameplayType, Func<RegionalTerminalGameplayData>> Type2GameplayDataCtor = new Dictionary<ETerminalGameplayType, Func<RegionalTerminalGameplayData>>
	{
		[ETerminalGameplayType.Activity] = () => new RegionalTerminalActivityData(),
		[ETerminalGameplayType.Function] = () => new RegionalTerminalFunctionData()
	};

	private List<int> PinnedGameplayIds = new List<int>();

	private readonly Dictionary<int, List<int>> FunctionConditionFinishedStateMap = new Dictionary<int, List<int>>();

	private TimerHandle? PinCdTimerHandle;

	private static RegionalTerminalModel? _Instance;

	public int CurrentAreaMapGroupId
	{
		get
		{
			return CurrentAreaMapGroupIdInternal;
		}
		set
		{
			int currentAreaMapGroupIdInternal = CurrentAreaMapGroupIdInternal;
			CurrentAreaMapGroupIdInternal = value;
			if (currentAreaMapGroupIdInternal != value)
			{
				EventSystem.Instance.Emit(EEventName.AreaMapGroupIdChanged);
			}
		}
	}

	public int CurrentUnlockAreaMapGroupId
	{
		get
		{
			if (UnlockAreaMapGroupId.Contains(CurrentAreaMapGroupIdInternal))
			{
				return CurrentAreaMapGroupIdInternal;
			}
			return 0;
		}
	}

	public bool IsInPinCd => PinCdTimerHandle != null;

	public bool BarFoldState
	{
		get
		{
			return LocalStorage.GetPlayer(ELocalStoragePlayerKey.RegionalTerminalBarFoldState, defaultValue: false);
		}
		set
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.RegionalTerminalBarFoldState, value);
		}
	}

	public static RegionalTerminalModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		foreach (AreaTerminal item2 in RegionalTerminalConfig.Instance.GetAllAreaTerminal())
		{
			AreaTerminal current = item2;
			RegionalTerminalGameplayData item = CreateGameplayData(current);
			if (!GroupDataMap.TryGetValue(current.GroupId, out RegionalTerminalGroupData value))
			{
				Nullable areaTerminalGroup = RegionalTerminalConfig.Instance.GetAreaTerminalGroup(current.GroupId);
				if (!areaTerminalGroup.HasValue)
				{
					continue;
				}
				value = new RegionalTerminalGroupData();
				value.GroupId = current.GroupId;
				RegionalTerminalGroupData regionalTerminalGroupData = value;
				AreaTerminalGroup value2 = areaTerminalGroup.Value;
				regionalTerminalGroupData.SortId = value2.SortId;
				GroupDataMap[current.GroupId] = value;
			}
			value.GameplayDataList.Add(item);
		}
		return true;
	}

	protected override bool OnClear()
	{
		GroupDataMap.Clear();
		GameplayDataMap.Clear();
		InstanceId2AreaMapGroupId.Clear();
		InstanceId2AreaMapGroupIdInit = false;
		return true;
	}

	private RegionalTerminalGameplayData CreateGameplayData(AreaTerminal config)
	{
		RegionalTerminalGameplayData regionalTerminalGameplayData = Type2GameplayDataCtor[(ETerminalGameplayType)config.GamePlayType]();
		regionalTerminalGameplayData.Id = config.Id;
		regionalTerminalGameplayData.GameplayId = config.GamePlayId;
		regionalTerminalGameplayData.SortId = config.SortId;
		regionalTerminalGameplayData.GroupId = config.GroupId;
		GameplayDataMap[config.Id] = regionalTerminalGameplayData;
		int[] array = config.AreaMapGroup();
		foreach (int key in array)
		{
			if (!AreaMapGroupId2GameplayIdList.TryGetValue(key, out List<int> value))
			{
				value = new List<int>();
				AreaMapGroupId2GameplayIdList[key] = value;
			}
			value.Add(config.Id);
		}
		return regionalTerminalGameplayData;
	}

	public List<RegionalTerminalGameplayData> GetGameplayDataList(bool withPinGameplay = true)
	{
		HashSet<int> hashSet = new HashSet<int>();
		List<RegionalTerminalGameplayData> list = new List<RegionalTerminalGameplayData>();
		if (withPinGameplay)
		{
			foreach (int pinnedGameplayId in GetPinnedGameplayIds())
			{
				hashSet.Add(pinnedGameplayId);
			}
		}
		foreach (int item in AreaMapGroupId2GameplayIdList.GetValueOrDefault(CurrentUnlockAreaMapGroupId, new List<int>()))
		{
			hashSet.Add(item);
		}
		foreach (int item2 in hashSet)
		{
			if (GameplayDataMap.TryGetValue(item2, out RegionalTerminalGameplayData value) && value.GetShowState())
			{
				list.Add(value);
			}
		}
		list.Sort(SortGameplayData);
		return list;
	}

	public int SortGameplayData(RegionalTerminalGameplayData a, RegionalTerminalGameplayData b)
	{
		bool flag = IsGameplayPin(a.Id);
		bool flag2 = IsGameplayPin(b.Id);
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		bool flag3 = !a.GetLockState();
		bool flag4 = !b.GetLockState();
		if (flag3 != flag4)
		{
			if (!flag3)
			{
				return 1;
			}
			return -1;
		}
		if (a.SortId != b.SortId)
		{
			return b.SortId.CompareTo(a.SortId);
		}
		return b.Id.CompareTo(a.Id);
	}

	public int? GetAreaMapGroupIdByInstanceId(int instanceId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (!InstanceId2AreaMapGroupIdInit)
		{
			foreach (AreaMapGroup item in RegionalTerminalConfig.Instance.GetAllAreaMapGroup())
			{
				AreaMapGroup current = item;
				Span<int> instanceDungeonBytes = current.GetInstanceDungeonBytes();
				for (int i = 0; i < instanceDungeonBytes.Length; i++)
				{
					int key = instanceDungeonBytes[i];
					InstanceId2AreaMapGroupId[key] = current.Id;
				}
			}
			InstanceId2AreaMapGroupIdInit = true;
		}
		return DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)InstanceId2AreaMapGroupId, instanceId);
	}

	public void SetUnlockAreaMapGroupId(int areaMapGroupId)
	{
		UnlockAreaMapGroupId.Add(areaMapGroupId);
	}

	public void InitGameplayPin(RepeatedField<int> gameplayIdList)
	{
		PinnedGameplayIds = new List<int>((IEnumerable<int>)gameplayIdList);
		Log.Instance.Info((ELogModule)57, (ELogAuthor)38, "[RegionalTerminal] 初始化终端信息", new ReadOnlySpan<(string, object)>(("PinnedIdList", (object)gameplayIdList)));
	}

	public void UpdateGameplayPin(int gameplayId, bool isPin)
	{
		int num = PinnedGameplayIds.IndexOf(gameplayId);
		if (isPin)
		{
			if (num == -1)
			{
				PinnedGameplayIds.Add(gameplayId);
			}
		}
		else if (num != -1)
		{
			PinnedGameplayIds.RemoveAt(num);
		}
		EventSystem.Instance.Emit(EEventName.RegionalTerminalGameplayPinUpdate, gameplayId, isPin);
	}

	public bool IsGameplayPin(int gameplayId)
	{
		return PinnedGameplayIds.Contains(gameplayId);
	}

	public List<int> GetPinnedGameplayIds()
	{
		return new List<int>(PinnedGameplayIds);
	}

	public void StartPinCdTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		ClearPinCdTimer();
		PinCdTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			ClearPinCdTimer();
		}), 1000f, (Stat)null, (string)null, true, 1f);
	}

	public void ClearPinCdTimer()
	{
		if (PinCdTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(PinCdTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(PinCdTimerHandle);
		}
		PinCdTimerHandle = null;
	}

	public void UpdateFuncIdConditionFinishedState(int funcId, RepeatedField<int> conditionIdList)
	{
		FunctionConditionFinishedStateMap[funcId] = new List<int>((IEnumerable<int>)conditionIdList);
	}

	public bool GetFuncIdConditionFinishedState(int funcId, int conditionId)
	{
		return FunctionConditionFinishedStateMap.GetValueOrDefault(funcId)?.Contains(conditionId) ?? false;
	}

	public static RegionalTerminalModel GetOrCreateInstance()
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
		_Instance = new RegionalTerminalModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RegionalTerminalModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
