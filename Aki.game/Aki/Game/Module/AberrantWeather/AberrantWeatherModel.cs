using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.Protocol;

namespace Aki.Game.Module.AberrantWeather;

[Model(0)]
public class AberrantWeatherModel : ModelBase
{
	private sealed class SeasonCycleState
	{
		public readonly int SeasonId;

		public int? NextSeasonId;

		public readonly double DurationSeconds;

		public double RemainingSeconds;

		public SeasonCycleState(int seasonId, int? nextSeasonId, double durationSeconds)
		{
			SeasonId = seasonId;
			NextSeasonId = nextSeasonId;
			DurationSeconds = durationSeconds;
			RemainingSeconds = durationSeconds;
		}
	}

	private readonly record struct SeasonRequest(long Serial, int Target, SeasonChangeReason Reason)
	{
		[CompilerGenerated]
		public void Deconstruct(out long Serial, out int Target, out SeasonChangeReason Reason)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected I4, but got Unknown
			Serial = this.Serial;
			Target = this.Target;
			Reason = (SeasonChangeReason)(int)this.Reason;
		}
	}

	private readonly record struct SeasonSnapshot(int WorldOwnerId, int SeasonId);

	private readonly HashSet<int> Unlocked = new HashSet<int>();

	private SeasonRequest? ActiveRequest;

	private int? ManualSwitchSeasonId;

	private long RequestSerial;

	private bool AutomaticRequestFailed;

	private int? InitialSeasonId;

	private int? PlayerLockedSeasonId;

	private SeasonCycleState? Cycle;

	private SeasonSnapshot? CachedSeason;

	private bool CachedGameplayLocked;

	private bool HasGameplayLockNotify;

	private static AberrantWeatherModel? _Instance;

	private AberrantWeatherConfig Config => AberrantWeatherConfig.Instance;

	internal int? CachedSeasonId => CachedSeason?.SeasonId;

	public int? CurrentSeasonId { get; private set; }

	public bool IsInSeasonRegion { get; private set; }

	internal bool IsAuthority { get; private set; }

	internal bool HasUnlockInfo { get; private set; }

	internal int? ActiveSeasonId { get; private set; }

	internal bool IsTransitionPlaying { get; private set; }

	public bool IsPlayerLocked
	{
		get
		{
			if (PlayerLockedSeasonId.HasValue)
			{
				return PlayerLockedSeasonId == CurrentSeasonId;
			}
			return false;
		}
	}

	public bool IsGameplayLocked { get; private set; }

	public bool IsSeasonLocked
	{
		get
		{
			if (!IsPlayerLocked)
			{
				return IsGameplayLocked;
			}
			return true;
		}
	}

	public bool IsSwitchRequestPending => ActiveRequest.HasValue;

	public bool IsTransitioning
	{
		get
		{
			if (!IsTransitionPlaying)
			{
				if (CurrentSeasonId.HasValue)
				{
					return CurrentSeasonId != ActiveSeasonId;
				}
				return false;
			}
			return true;
		}
	}

	public static AberrantWeatherModel Instance => _Instance;

	public bool IsSeasonUnlocked(int seasonId)
	{
		return Unlocked.Contains(seasonId);
	}

	public IReadOnlyList<int> GetUnlockedSeasonIds()
	{
		return NoLinq.OrderToArray((IEnumerable<int>)Unlocked);
	}

	public SeasonPanelInfo GetSeasonPanelInfo()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		List<SeasonSwitchInfo> list = new List<SeasonSwitchInfo>();
		IReadOnlyList<SeasonWeather> seasonConfigAll = Config.GetSeasonConfigAll();
		if (seasonConfigAll != null)
		{
			foreach (SeasonWeather item in seasonConfigAll)
			{
				SeasonWeather current = item;
				list.Add(new SeasonSwitchInfo
				{
					SeasonId = current.Id,
					IsUnlocked = IsSeasonUnlocked(current.Id),
					BlockReason = GetSwitchBlockReason(current.Id)
				});
			}
		}
		return new SeasonPanelInfo
		{
			CurrentSeasonId = CurrentSeasonId,
			IsTransitioning = IsTransitioning,
			IsRequestPending = IsSwitchRequestPending,
			IsPlayerLocked = IsPlayerLocked,
			IsGameplayLocked = IsGameplayLocked,
			Seasons = list,
			CycleInfo = GetSeasonCycleInfo()
		};
	}

	public SeasonCycleInfo? GetSeasonCycleInfo()
	{
		SeasonCycleState cycle = Cycle;
		if (!IsAuthority || cycle == null)
		{
			return null;
		}
		return new SeasonCycleInfo(cycle.SeasonId, cycle.NextSeasonId, cycle.DurationSeconds, cycle.RemainingSeconds);
	}

	internal bool UpdateUnlockInfo(IEnumerable<int> ids)
	{
		HashSet<int> hashSet = NoLinq.ToHashSet<int>(ids);
		if (HasUnlockInfo && Unlocked.SetEquals(hashSet))
		{
			return false;
		}
		Unlocked.Clear();
		Unlocked.UnionWith(hashSet);
		HasUnlockInfo = true;
		FillMissingPreview();
		return true;
	}

	internal int[] AddUnlockedSeasons(IEnumerable<int> ids)
	{
		List<int> list = new List<int>();
		foreach (int id in ids)
		{
			if (Unlocked.Add(id))
			{
				list.Add(id);
			}
		}
		if (list.Count > 0)
		{
			FillMissingPreview();
		}
		return list.ToArray();
	}

	internal void EnterSeasonArea(bool authority, int worldOwner)
	{
		ClearSeasonRegionState();
		IsInSeasonRegion = true;
		IsAuthority = authority;
		CurrentSeasonId = GetWorldSeasonId(worldOwner);
		IsGameplayLocked = CachedGameplayLocked;
	}

	internal int? GetWorldSeasonId(int worldOwner)
	{
		SeasonSnapshot? cachedSeason = CachedSeason;
		if (cachedSeason.HasValue)
		{
			SeasonSnapshot valueOrDefault = cachedSeason.GetValueOrDefault();
			if (valueOrDefault.WorldOwnerId == worldOwner)
			{
				return valueOrDefault.SeasonId;
			}
		}
		return null;
	}

	internal bool SetAuthority(bool authority)
	{
		if (IsAuthority == authority)
		{
			return false;
		}
		IsAuthority = authority;
		ActiveRequest = null;
		AutomaticRequestFailed = false;
		InitialSeasonId = null;
		if (!authority)
		{
			PlayerLockedSeasonId = null;
			Cycle = null;
		}
		else if (IsInSeasonRegion && ActiveSeasonId.HasValue)
		{
			StartCycle(ActiveSeasonId.Value);
		}
		return true;
	}

	internal int? SelectInitialSeasonTarget()
	{
		if (!IsInSeasonRegion || !IsAuthority || !HasUnlockInfo || CurrentSeasonId.HasValue || IsGameplayLocked || IsSwitchRequestPending || AutomaticRequestFailed)
		{
			_ = CurrentSeasonId.HasValue;
			return null;
		}
		if (InitialSeasonId.HasValue)
		{
			return InitialSeasonId;
		}
		int[] array = NoLinq.WhereToArray<int>((IEnumerable<int>)Unlocked, (Func<int, bool>)((int id) => Config.GetSeasonConfig(id).HasValue));
		Array.Sort(array);
		if (array.Length == 0)
		{
			return null;
		}
		InitialSeasonId = array[Random.Shared.Next(array.Length)];
		return InitialSeasonId;
	}

	internal long? BeginRequest(int target, SeasonChangeReason reason)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInSeasonRegion || !IsAuthority || IsSwitchRequestPending || IsSeasonLocked || !Config.GetSeasonConfig(target).HasValue || !Unlocked.Contains(target) || ((int)reason == 0 && AutomaticRequestFailed))
		{
			return null;
		}
		SeasonRequest value = new SeasonRequest(++RequestSerial, target, reason);
		ActiveRequest = value;
		AutomaticRequestFailed = false;
		return value.Serial;
	}

	internal bool FailRequest(long serial)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		if (!ActiveRequest.HasValue)
		{
			return false;
		}
		SeasonRequest value = ActiveRequest.Value;
		if (value.Serial != serial)
		{
			return false;
		}
		ActiveRequest = null;
		AutomaticRequestFailed = (int)value.Reason == 0;
		return true;
	}

	internal bool ApplySeasonChange(int seasonId, int worldOwner)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		if (!Config.GetSeasonConfig(seasonId).HasValue)
		{
			return false;
		}
		CachedSeason = new SeasonSnapshot(worldOwner, seasonId);
		if (!IsInSeasonRegion)
		{
			return true;
		}
		if (CurrentSeasonId == seasonId)
		{
			ref SeasonRequest? activeRequest = ref ActiveRequest;
			if (!activeRequest.HasValue || activeRequest.GetValueOrDefault().Target != seasonId)
			{
				return false;
			}
			ActiveRequest = null;
			AutomaticRequestFailed = false;
			return true;
		}
		CurrentSeasonId = seasonId;
		SeasonRequest? activeRequest2 = ActiveRequest;
		int? manualSwitchSeasonId;
		if (activeRequest2.HasValue)
		{
			SeasonRequest valueOrDefault = activeRequest2.GetValueOrDefault();
			if ((int)valueOrDefault.Reason == 1 && valueOrDefault.Target == seasonId)
			{
				manualSwitchSeasonId = seasonId;
				goto IL_00db;
			}
		}
		manualSwitchSeasonId = null;
		goto IL_00db;
		IL_00db:
		ManualSwitchSeasonId = manualSwitchSeasonId;
		ActiveRequest = null;
		AutomaticRequestFailed = false;
		InitialSeasonId = null;
		if (PlayerLockedSeasonId != seasonId)
		{
			PlayerLockedSeasonId = null;
		}
		return true;
	}

	internal void StartSeason(int seasonId, bool transitionPlaying = false)
	{
		ActiveSeasonId = seasonId;
		IsTransitionPlaying = transitionPlaying;
		StartCycle(seasonId);
	}

	internal void CompleteTransition()
	{
		IsTransitionPlaying = false;
	}

	internal bool ConsumeManualSwitch()
	{
		if (!ManualSwitchSeasonId.HasValue || ManualSwitchSeasonId != ActiveSeasonId)
		{
			return false;
		}
		ManualSwitchSeasonId = null;
		return true;
	}

	internal void AdvanceCycle(double seconds)
	{
		if (!IsInSeasonRegion || !IsAuthority || IsSeasonLocked)
		{
			return;
		}
		SeasonCycleState cycle = Cycle;
		if (cycle != null && double.IsFinite(seconds) && !(seconds <= 0.0))
		{
			double remainingSeconds = cycle.RemainingSeconds;
			cycle.RemainingSeconds = Math.Max(0.0, remainingSeconds - seconds);
			if (remainingSeconds > 0.0)
			{
				_ = cycle.RemainingSeconds;
				_ = 0.0;
			}
		}
	}

	internal int? GetExpiredTarget()
	{
		SeasonCycleState cycle = Cycle;
		if (!IsInSeasonRegion || !IsAuthority || IsSeasonLocked || IsTransitioning || IsSwitchRequestPending || AutomaticRequestFailed || cycle == null)
		{
			return null;
		}
		if (cycle.SeasonId == CurrentSeasonId && cycle.RemainingSeconds <= 0.0)
		{
			return cycle.NextSeasonId;
		}
		return null;
	}

	private void ResetCycleTime()
	{
		SeasonCycleState cycle = Cycle;
		if (cycle != null)
		{
			if (cycle.RemainingSeconds != cycle.DurationSeconds)
			{
				_ = 1;
			}
			else
				_ = AutomaticRequestFailed;
			cycle.RemainingSeconds = cycle.DurationSeconds;
			AutomaticRequestFailed = false;
		}
	}

	internal bool SetPlayerLocked(bool locked)
	{
		if (!IsInSeasonRegion || !IsAuthority || !CurrentSeasonId.HasValue || IsGameplayLocked || IsTransitioning || IsSwitchRequestPending || IsPlayerLocked == locked)
		{
			return false;
		}
		PlayerLockedSeasonId = (locked ? CurrentSeasonId : ((int?)null));
		if (!locked)
		{
			ResetCycleTime();
		}
		return true;
	}

	internal bool SetInitialGameplayLocked(bool locked)
	{
		if (HasGameplayLockNotify)
		{
			return false;
		}
		return ApplyGameplayLockState(locked);
	}

	internal bool SetGameplayLocked(bool locked)
	{
		HasGameplayLockNotify = true;
		return ApplyGameplayLockState(locked);
	}

	private bool ApplyGameplayLockState(bool locked)
	{
		CachedGameplayLocked = locked;
		if (!IsInSeasonRegion || IsGameplayLocked == locked)
		{
			return false;
		}
		IsGameplayLocked = locked;
		if (!locked)
		{
			ResetCycleTime();
		}
		return true;
	}

	internal ESeasonSwitchBlockReason GetSwitchBlockReason(int seasonId)
	{
		if (IsGameplayLocked)
		{
			return ESeasonSwitchBlockReason.GameplayLocked;
		}
		if (IsPlayerLocked)
		{
			return ESeasonSwitchBlockReason.PlayerLocked;
		}
		if (!IsInSeasonRegion)
		{
			return ESeasonSwitchBlockReason.OutsideRegion;
		}
		if (!IsAuthority)
		{
			return ESeasonSwitchBlockReason.NotAuthority;
		}
		if (!CurrentSeasonId.HasValue || !ActiveSeasonId.HasValue)
		{
			return ESeasonSwitchBlockReason.NotInitialized;
		}
		if (!Config.GetSeasonConfig(seasonId).HasValue)
		{
			return ESeasonSwitchBlockReason.InvalidSeason;
		}
		if (!Unlocked.Contains(seasonId))
		{
			return ESeasonSwitchBlockReason.SeasonNotUnlocked;
		}
		if (IsSwitchRequestPending)
		{
			return ESeasonSwitchBlockReason.RequestPending;
		}
		if (IsTransitioning)
		{
			return ESeasonSwitchBlockReason.Transitioning;
		}
		if (CurrentSeasonId == seasonId)
		{
			return ESeasonSwitchBlockReason.AlreadyCurrent;
		}
		return ESeasonSwitchBlockReason.None;
	}

	internal void ClearSeasonSnapshot()
	{
		CachedSeason = null;
		CachedGameplayLocked = false;
		HasGameplayLockNotify = false;
	}

	internal void ClearSeasonRegionState()
	{
		IsInSeasonRegion = false;
		IsAuthority = false;
		CurrentSeasonId = null;
		ActiveSeasonId = null;
		IsTransitionPlaying = false;
		InitialSeasonId = null;
		PlayerLockedSeasonId = null;
		IsGameplayLocked = false;
		Cycle = null;
		ActiveRequest = null;
		ManualSwitchSeasonId = null;
		AutomaticRequestFailed = false;
	}

	protected override bool OnClear()
	{
		ClearSeasonSnapshot();
		ClearSeasonRegionState();
		Unlocked.Clear();
		HasUnlockInfo = false;
		return true;
	}

	private void StartCycle(int seasonId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		AutomaticRequestFailed = false;
		Nullable seasonConfig = Config.GetSeasonConfig(seasonId);
		int? num;
		if (!seasonConfig.HasValue)
		{
			num = null;
		}
		else
		{
			SeasonWeather valueOrDefault = seasonConfig.GetValueOrDefault();
			num = valueOrDefault.Duration;
		}
		int? num2 = num;
		if (!IsAuthority)
		{
			Cycle = null;
		}
		else if (!num2.HasValue || num2.Value <= 0)
		{
			Cycle = null;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("seasonId", seasonId);
			buffer[1] = ("duration", num2);
			instance.Error((ELogModule)360, (ELogAuthor)101, "季节周期配置无效，无法自动轮转", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			SeasonCycleState seasonCycleState = (Cycle = new SeasonCycleState(seasonId, SelectNextSeason(seasonId), num2.Value));
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("seasonId", seasonCycleState.SeasonId);
			buffer2[1] = ("nextSeasonId", seasonCycleState.NextSeasonId);
			buffer2[2] = ("durationSeconds", seasonCycleState.DurationSeconds);
			buffer2[3] = ("transitionPlaying", IsTransitionPlaying);
			buffer2[4] = ("locked", IsSeasonLocked);
			instance2.Info((ELogModule)360, (ELogAuthor)101, "异象季节周期开始", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	private int? SelectNextSeason(int seasonId)
	{
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
		foreach (KeyValuePair<int, int> item in NoLinq.OrderByToList<KeyValuePair<int, int>, int>((IEnumerable<KeyValuePair<int, int>>)Config.GetNextSeasonWeights(seasonId), (Func<KeyValuePair<int, int>, int>)((KeyValuePair<int, int> pair) => pair.Key)))
		{
			string text = null;
			if (item.Value < 0)
			{
				text = "权重为负数";
			}
			else if (item.Key == seasonId)
			{
				text = "目标季节与来源季节相同";
			}
			else if (!Config.GetSeasonConfig(item.Key).HasValue)
			{
				text = "目标季节不存在";
			}
			if (text != null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("sourceSeasonId", seasonId);
				buffer[1] = ("targetSeasonId", item.Key);
				buffer[2] = ("weight", item.Value);
				buffer[3] = ("reason", text);
				instance.Error((ELogModule)360, (ELogAuthor)101, "异象季节随机权重配置无效，跳过该项", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (item.Value != 0 && Unlocked.Contains(item.Key))
			{
				list.Add(item);
			}
		}
		long num = NoLinq.Sum<KeyValuePair<int, int>>((IEnumerable<KeyValuePair<int, int>>)list, (Func<KeyValuePair<int, int>, long>)((KeyValuePair<int, int> pair) => pair.Value));
		if (num == 0L)
		{
			return null;
		}
		long num2 = Random.Shared.NextInt64(num);
		foreach (KeyValuePair<int, int> item2 in list)
		{
			if (num2 < item2.Value)
			{
				return item2.Key;
			}
			num2 -= item2.Value;
		}
		return null;
	}

	private void FillMissingPreview()
	{
		SeasonCycleState cycle = Cycle;
		if (IsAuthority && cycle != null && !cycle.NextSeasonId.HasValue)
		{
			int? num = SelectNextSeason(cycle.SeasonId);
			if (num.HasValue)
			{
				cycle.NextSeasonId = num.Value;
			}
		}
	}

	public static AberrantWeatherModel GetOrCreateInstance()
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
		_Instance = new AberrantWeatherModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AberrantWeatherModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
