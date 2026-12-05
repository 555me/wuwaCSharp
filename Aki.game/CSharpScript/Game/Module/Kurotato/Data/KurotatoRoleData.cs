using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoRoleData
{
	private readonly KurotatoCharacter Config;

	private bool IsUnLockInternal;

	private int HistoryWaveInternal;

	private int HistoryKillNumInternal;

	private readonly int ActivityId;

	private KurotatoInstInfo? ArchivedDataInternal;

	private List<int>? InitItemIdsInternal;

	public bool IsUnLock
	{
		get
		{
			return IsUnLockInternal;
		}
		set
		{
			IsUnLockInternal = value;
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

	public bool HasHistory => HistoryWaveInternal != 0;

	public bool HasArchived => ArchivedDataInternal != null;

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

	public bool HasHandBookRedDot
	{
		get
		{
			if (!IsUnLock || ConditionId == 0)
			{
				return false;
			}
			return ActivityModel.Instance.GetActivityCacheData(ActivityId, 0, 1, Id, 0) == 0;
		}
	}

	public bool HasRoleSelectRedDot
	{
		get
		{
			if (!IsUnLock || ConditionId == 0)
			{
				return false;
			}
			return ActivityModel.Instance.GetActivityCacheData(ActivityId, 0, 5, Id, 0) == 0;
		}
	}

	public bool NeedPlayUnlockAnim
	{
		get
		{
			if (!IsUnLock || ConditionId == 0)
			{
				return false;
			}
			return ActivityModel.Instance.GetActivityCacheData(ActivityId, 0, 6, Id, 0) == 0;
		}
	}

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoCharacter config = Config;
			return config.Id;
		}
	}

	public string Name
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoCharacter config = Config;
			return config.Name;
		}
	}

	public string Desc
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoCharacter config = Config;
			return config.Desc;
		}
	}

	public string[] DescParam
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			KurotatoCharacter config = Config;
			int descParamsLength = config.DescParamsLength;
			string[] array = new string[descParamsLength];
			for (int i = 0; i < descParamsLength; i++)
			{
				int num = i;
				config = Config;
				array[num] = config.DescParams(i);
			}
			return array;
		}
	}

	public int RealRoleId => KurotatoModel.Instance.GetRoleDataByKurotatoRoleId(Id).GetDataId();

	public int RealRoleSkinId => KurotatoModel.Instance.GetRoleDataByKurotatoRoleId(Id).GetRoleSkinId();

	public List<int> InitItemIds
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			if (InitItemIdsInternal == null)
			{
				InitItemIdsInternal = new List<int>();
				KurotatoCharacter config = Config;
				int initItemIdsLength = config.InitItemIdsLength;
				for (int i = 0; i < initItemIdsLength; i++)
				{
					config = Config;
					int num = config.InitItemIds(i);
					Nullable itemConfigByItemId = KurotatoConfig.Instance.GetItemConfigByItemId(num);
					if (itemConfigByItemId.HasValue)
					{
						KurotatoItem value = itemConfigByItemId.Value;
						if (value.Type == 2)
						{
							InitItemIdsInternal.Add(num);
						}
					}
				}
			}
			return InitItemIdsInternal;
		}
	}

	public List<int> InitWeaponIds
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			List<int> list = new List<int>();
			KurotatoCharacter config = Config;
			int initWeaponIdsLength = config.InitWeaponIdsLength;
			for (int i = 0; i < initWeaponIdsLength; i++)
			{
				config = Config;
				list.Add(config.InitWeaponIds(i));
			}
			return list;
		}
	}

	public int ConditionId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoCharacter config = Config;
			return config.UnlockConditionId;
		}
	}

	public int JumpLevelId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoCharacter config = Config;
			return config.JumpLevelId;
		}
	}

	public int SortId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			KurotatoCharacter config = Config;
			return config.SortId;
		}
	}

	public KurotatoRoleData(KurotatoCharacter config, int activityId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		ActivityId = activityId;
	}

	public void ReadHandBookRedDot(bool emitEvent = true)
	{
		if (IsUnLock && HasHandBookRedDot)
		{
			ActivityModel.Instance.SaveActivityData(ActivityId, 1, Id, 0, 1);
			if (emitEvent)
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
				EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoRoleRedDot);
			}
		}
	}

	public void ReadRoleSelectRedDot()
	{
		if (IsUnLock && HasRoleSelectRedDot)
		{
			ActivityModel.Instance.SaveActivityData(ActivityId, 5, Id, 0, 1);
		}
	}

	public void MarkUnlockAnimPlayed()
	{
		if (NeedPlayUnlockAnim)
		{
			ActivityModel.Instance.SaveActivityData(ActivityId, 6, Id, 0, 1);
		}
	}
}
