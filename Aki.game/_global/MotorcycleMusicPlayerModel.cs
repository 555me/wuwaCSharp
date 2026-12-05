using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.BattleUi;

[Model(0)]
public class MotorcycleMusicPlayerModel : ModelBase
{
	private List<int> FavoriteMusicList = new List<int>();

	private int CurPlayMusicId = -1;

	private int CurPlayAlbum = -1;

	public HashSet<int> UnlockMusicIds = new HashSet<int>();

	private EMotorMusicPlayMode PlayMode;

	private bool IsPause;

	private int PrevMusicId = -1;

	private HashSet<int>? MusicNewSet;

	public int CurrentPlayMusicTotalTime;

	private List<int> CurrentPlayList = new List<int>();

	private readonly Dictionary<int, List<PhonographMusic>> Album2MusicCache = new Dictionary<int, List<PhonographMusic>>();

	private readonly Dictionary<int, IAlbumTimeInfo> AlbumTimeInfoMap = new Dictionary<int, IAlbumTimeInfo>();

	private readonly Dictionary<int, IAlbumTimeInfo> MusicId2TimeInfoMap = new Dictionary<int, IAlbumTimeInfo>();

	private int DisableCount;

	private int VisibleState;

	private static MotorcycleMusicPlayerModel? _Instance;

	public bool IsEnable => VisibleStateUtil.GetVisible(VisibleState);

	public static MotorcycleMusicPlayerModel Instance => _Instance;

	public void IncreaseDisableCount()
	{
		DisableCount++;
		UpdateDisableVisibleState();
	}

	public void DecreaseDisableCount()
	{
		DisableCount--;
		UpdateDisableVisibleState();
	}

	public void SetFunctionEnable(bool isEnable)
	{
		VisibleState = VisibleStateUtil.SetVisible(VisibleState, isEnable);
	}

	public void SetFightMusicEnable(bool isEnable)
	{
		VisibleState = VisibleStateUtil.SetVisible(VisibleState, isEnable, 2);
	}

	private void UpdateDisableVisibleState()
	{
		bool bVisible = DisableCount == 0;
		VisibleState = VisibleStateUtil.SetVisible(VisibleState, bVisible, 1);
	}

	public bool LoadLocalStorageData()
	{
		MusicNewSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MotorcycleMusicRedDot);
		PlayMode = LocalStorage.GetPlayer(ELocalStoragePlayerKey.MotorcyclePlayMode, EMotorMusicPlayMode.Order);
		IsPause = LocalStorage.GetPlayer(ELocalStoragePlayerKey.MotorcycleMusicIsPause, defaultValue: false);
		return true;
	}

	public bool IsMusicFavorite(int id)
	{
		return FavoriteMusicList.Contains(id);
	}

	public bool ToggleMusicFavorite(int id)
	{
		if (IsMusicFavorite(id))
		{
			int num = FavoriteMusicList.IndexOf(id);
			if (num != -1)
			{
				FavoriteMusicList.RemoveAt(num);
			}
		}
		else
		{
			if (FavoriteMusicList.Count >= MotorcycleMusicPlayerConfig.Instance.GetFavoriteCountLimit())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorMusicTips06");
				return false;
			}
			FavoriteMusicList.Insert(0, id);
		}
		return true;
	}

	public IReadOnlyList<int> GetFavoriteMusicList()
	{
		return FavoriteMusicList;
	}

	public void SetFavoriteMusicList(IReadOnlyList<int> musicList)
	{
		FavoriteMusicList = new List<int>(musicList);
	}

	public IReadOnlyList<int> GetCurrentPlayList()
	{
		return CurrentPlayList;
	}

	public void SetPlayList(List<int> musicList)
	{
		CurrentPlayList = musicList;
	}

	public bool IsMusicUnlock(int id)
	{
		return PhonographModel.Instance.IsUnlockMusic(id);
	}

	public List<PhonographMusic> GetMusicByAlbum(int albumId)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (albumId == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
		{
			List<PhonographMusic> list = new List<PhonographMusic>();
			{
				foreach (int favoriteMusic in FavoriteMusicList)
				{
					Nullable musicById = PhonographConfig.Instance.GetMusicById(favoriteMusic);
					if (musicById.HasValue)
					{
						list.Add(musicById.Value);
					}
				}
				return list;
			}
		}
		if (Album2MusicCache.ContainsKey(albumId))
		{
			return Album2MusicCache[albumId];
		}
		List<PhonographMusic> list2 = NoLinq.WhereToList<PhonographMusic>((IEnumerable<PhonographMusic>)(PhonographConfig.Instance.GetMusicList() ?? new List<PhonographMusic>()), (Func<PhonographMusic, bool>)((PhonographMusic music) => NoLinq.Contains<int>(music.GetAlbumBytes(), albumId)));
		Album2MusicCache[albumId] = list2;
		return list2;
	}

	public List<PhonographMusic> GetUnlockMusicByAlbum(int albumId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		List<PhonographMusic> musicByAlbum = GetMusicByAlbum(albumId);
		if (albumId == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
		{
			return musicByAlbum;
		}
		List<PhonographMusic> list = new List<PhonographMusic>();
		foreach (PhonographMusic item in musicByAlbum)
		{
			PhonographMusic current = item;
			if (IsMusicUnlock(current.Id))
			{
				list.Add(current);
			}
		}
		list.Sort((PhonographMusic a, PhonographMusic b) => a.Id.CompareTo(b.Id));
		return list;
	}

	public int GetCurPlayMusicId()
	{
		return CurPlayMusicId;
	}

	public void SetCurPlayMusic(int albumId, int id)
	{
		if (albumId == CurPlayAlbum)
		{
			PrevMusicId = CurPlayMusicId;
		}
		else
		{
			CurPlayAlbum = albumId;
			PrevMusicId = -1;
		}
		CurPlayMusicId = id;
		IsPause = false;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorcycleCurPlayAlbumId, albumId);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorcycleCurPlayMusicId, id);
	}

	public int GetPrevMusicId()
	{
		return PrevMusicId;
	}

	public void ClearPrevMusicId()
	{
		PrevMusicId = -1;
	}

	public int GetCurPlayAlbum()
	{
		return CurPlayAlbum;
	}

	public int GetDefaultMusicId()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		List<PhonographMusic> unlockMusicByAlbum = GetUnlockMusicByAlbum(1);
		if (unlockMusicByAlbum.Count <= 0)
		{
			return -1;
		}
		PhonographMusic val = unlockMusicByAlbum[0];
		return val.Id;
	}

	public void SwitchToDefaultAlbumWithoutPlay()
	{
		int defaultMusicId = GetDefaultMusicId();
		if (defaultMusicId != -1)
		{
			SetCurPlayMusic(1, defaultMusicId);
			SetIsPause(isPause: true);
			ClearPrevMusicId();
		}
	}

	public bool GetIsPause()
	{
		return IsPause;
	}

	public void SetIsPause(bool isPause, bool saveToLocalStorage = false)
	{
		IsPause = isPause;
		if (saveToLocalStorage)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorcycleMusicIsPause, isPause);
		}
	}

	public EMotorMusicPlayMode GetPlayMode()
	{
		return PlayMode;
	}

	public void SetCurPlayMode(EMotorMusicPlayMode mode)
	{
		PlayMode = mode;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorcyclePlayMode, mode);
	}

	public bool IsMusicNew(int id)
	{
		if (MusicNewSet == null)
		{
			MusicNewSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MotorcycleMusicRedDot);
		}
		if (IsMusicUnlock(id))
		{
			return MusicNewSet?.Contains(id) ?? false;
		}
		return false;
	}

	public void AddMusicListToNew(List<int> musicList)
	{
		if (MusicNewSet == null)
		{
			MusicNewSet = new HashSet<int>();
		}
		foreach (int music in musicList)
		{
			if (!MusicNewSet.Contains(music))
			{
				MusicNewSet.Add(music);
			}
		}
		SaveCacheMusicNewData();
	}

	public void ClearMusicNew(int id)
	{
		if (MusicNewSet != null && MusicNewSet.Contains(id))
		{
			MusicNewSet.Remove(id);
			SaveCacheMusicNewData();
		}
	}

	public void SaveCacheMusicNewData()
	{
		if (MusicNewSet != null)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorcycleMusicRedDot, MusicNewSet);
		}
	}

	public bool CheckAlbumHasNewMusic(int albumId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhonographMusic item in GetMusicByAlbum(albumId))
		{
			PhonographMusic current = item;
			if (IsMusicNew(current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public void ClearAlbum2MusicCache()
	{
		Album2MusicCache.Clear();
	}

	public void SetAlbumTimeInfoMaps(IReadOnlyDictionary<int, IAlbumTimeInfo> albumMap, IReadOnlyDictionary<int, IAlbumTimeInfo> musicMap)
	{
		AlbumTimeInfoMap.Clear();
		MusicId2TimeInfoMap.Clear();
		foreach (KeyValuePair<int, IAlbumTimeInfo> item in albumMap)
		{
			AlbumTimeInfoMap[item.Key] = item.Value;
		}
		foreach (KeyValuePair<int, IAlbumTimeInfo> item2 in musicMap)
		{
			MusicId2TimeInfoMap[item2.Key] = item2.Value;
		}
	}

	public void ClearAlbumTimeInfos()
	{
		AlbumTimeInfoMap.Clear();
		MusicId2TimeInfoMap.Clear();
	}

	public bool IsTimeLimitAlbum(int albumId)
	{
		if (AlbumTimeInfoMap.TryGetValue(albumId, out IAlbumTimeInfo value) && value != null && (value.BeginTime != 0L || value.EndTime != 0L))
		{
			return true;
		}
		return false;
	}

	public bool ShouldFallbackForExpired(int albumId)
	{
		if (albumId == -1)
		{
			return false;
		}
		return GetAlbumTimeState(albumId).State == EAlbumTimeState.Expired;
	}

	private (EAlbumTimeState State, IAlbumTimeInfo? Info, long NowSec) GetAlbumTimeState(int albumId)
	{
		long item = 0L;
		AlbumTimeInfoMap.TryGetValue(albumId, out IAlbumTimeInfo value);
		if (value == null)
		{
			return (State: EAlbumTimeState.Expired, Info: null, NowSec: item);
		}
		if (value.BeginTime == 0L && value.EndTime == 0L)
		{
			return (State: EAlbumTimeState.NoLimit, Info: value, NowSec: item);
		}
		item = (long)Math.Floor(TimeUtil.Instance.GetServerTime());
		if (value.BeginTime != 0L && item < value.BeginTime)
		{
			return (State: EAlbumTimeState.NotStarted, Info: value, NowSec: item);
		}
		if (value.EndTime != 0L && item >= value.EndTime)
		{
			return (State: EAlbumTimeState.Expired, Info: value, NowSec: item);
		}
		return (State: EAlbumTimeState.InRange, Info: value, NowSec: item);
	}

	public bool IsAlbumInTimeRange(int albumId)
	{
		EAlbumTimeState item = GetAlbumTimeState(albumId).State;
		_ = 3;
		if (item != EAlbumTimeState.NoLimit)
		{
			return item == EAlbumTimeState.InRange;
		}
		return true;
	}

	public bool IsTimeLimitMusic(int musicId)
	{
		if (MusicId2TimeInfoMap.TryGetValue(musicId, out IAlbumTimeInfo value) && value != null && (value.BeginTime != 0L || value.EndTime != 0L))
		{
			return true;
		}
		return false;
	}

	public IAlbumTimeInfo? GetAlbumTimeInfo(int albumId)
	{
		AlbumTimeInfoMap.TryGetValue(albumId, out IAlbumTimeInfo value);
		return value;
	}

	public string GetAlbumTimeLimitRemainText(int albumId)
	{
		var (eAlbumTimeState, albumTimeInfo, num) = GetAlbumTimeState(albumId);
		if (eAlbumTimeState != EAlbumTimeState.InRange || albumTimeInfo == null)
		{
			if (eAlbumTimeState == EAlbumTimeState.NotStarted)
			{
			}
			return string.Empty;
		}
		long num2 = albumTimeInfo.EndTime - num;
		return TimeUtil.Instance.GetRemainTimeDataFormat8(num2).CountDownText;
	}

	public static MotorcycleMusicPlayerModel GetOrCreateInstance()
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
		_Instance = new MotorcycleMusicPlayerModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorcycleMusicPlayerModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
