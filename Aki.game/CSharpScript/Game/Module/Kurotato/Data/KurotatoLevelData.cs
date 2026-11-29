using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoLevelData
{
	private readonly KurotatoLevel Config;

	private readonly int ActivityId;

	private bool IsUnLockInternal;

	private bool IsFinishedInternal;

	private long UnlockTimeInternal;

	private int HistoryWaveInternal;

	private int HistoryKillNumInternal;

	private int HistoryRoleIdInternal;

	private KurotatoInstInfo? ArchivedDataInternal;

	public long UnlockTime
	{
		get
		{
			return UnlockTimeInternal;
		}
		set
		{
			UnlockTimeInternal = value;
		}
	}

	public bool IsUnLock
	{
		get
		{
			if (!IsReachUnlockTime())
			{
				return false;
			}
			return IsUnLockInternal;
		}
		set
		{
			IsUnLockInternal = value;
		}
	}

	public bool IsFinished
	{
		get
		{
			return IsFinishedInternal;
		}
		set
		{
			IsFinishedInternal = value;
		}
	}

	public int HistoryWave
	{
		get
		{
			return HistoryWaveInternal;
		}
		set
		{
			HistoryWaveInternal = value;
		}
	}

	public int HistoryKillNum
	{
		get
		{
			return HistoryKillNumInternal;
		}
		set
		{
			HistoryKillNumInternal = value;
		}
	}

	public int HistoryRoleId
	{
		get
		{
			return HistoryRoleIdInternal;
		}
		set
		{
			HistoryRoleIdInternal = value;
		}
	}

	public int ArchiveWave
	{
		get
		{
			KurotatoInstInfo? archivedDataInternal = ArchivedDataInternal;
			if (archivedDataInternal == null)
			{
				return -1;
			}
			return archivedDataInternal.CurWave;
		}
	}

	public bool IsArchiveSpecialWave
	{
		get
		{
			KurotatoInstInfo? archivedDataInternal = ArchivedDataInternal;
			if (archivedDataInternal == null)
			{
				return false;
			}
			return archivedDataInternal.WaveType == 1;
		}
	}

	public KurotatoInstInfo? ArchivedData
	{
		get
		{
			return ArchivedDataInternal;
		}
		set
		{
			ArchivedDataInternal = value;
		}
	}

	public bool HasArchivedData => ArchivedDataInternal != null;

	public bool HasHistory => HistoryRoleIdInternal != 0;

	public bool HasRedDot
	{
		get
		{
			if (!IsUnLock)
			{
				return false;
			}
			return ActivityModel.Instance.GetActivityCacheData(ActivityId, 0, 4, Id, 0) == 0;
		}
	}

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoLevel config = Config;
			return config.Id;
		}
	}

	public string Name
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoLevel config = Config;
			return config.Name;
		}
	}

	public int PreId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoLevel config = Config;
			return config.PerId;
		}
	}

	public string Number
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoLevel config = Config;
			return config.Number;
		}
	}

	public bool IsEndless
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoLevel config = Config;
			return config.LevelGroup == 3;
		}
	}

	public int TotalWave
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoLevel config = Config;
			return config.TotalWave;
		}
	}

	public int SortId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoLevel config = Config;
			return config.SortId;
		}
	}

	public int LevelGroup
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoLevel config = Config;
			return config.LevelGroup;
		}
	}

	public int Difficulty
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoLevel config = Config;
			return config.Difficulty;
		}
	}

	public KurotatoLevelData(KurotatoLevel config, int activityId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		ActivityId = activityId;
	}

	public bool IsReachUnlockTime()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (UnlockTimeInternal == 0L)
		{
			return true;
		}
		return (double)UnlockTime < serverTime;
	}

	public void ReadRedDot()
	{
		if (IsUnLock && HasRedDot)
		{
			ActivityModel.Instance.SaveActivityData(ActivityId, 4, Id, 0, 1);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		}
	}
}
