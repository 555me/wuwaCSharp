using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class ActivityRoleTowerData : ActivityBaseData
{
	private enum ERoleTowerStorageKey
	{
		FirstOpenPage,
		FirstClickTeach,
		NewLevelRead,
		UnlockReadInitialized,
		NewRecordRead,
		NewRecordReadInitialized,
		NewLevelOuterRead
	}

	public enum ENewLevelRedDotDepth
	{
		ActivityTab = 1,
		EnterButton,
		RoleGroupButton
	}

	private const int CacheUnread = 0;

	private const int CacheRead = 1;

	private const int CacheNewRecordUnread = 2;

	protected override void OnInit(ActivityData data)
	{
		RoleTowerModel.Instance.SetActivityId(data.Id);
	}

	protected override void PhraseEx(ActivityData data)
	{
		if (((data != null) ? data.RoleTowerActivityData : null) != null)
		{
			RoleTowerModel.Instance.OnActivityData(data.RoleTowerActivityData);
			EnsureUnlockReadInitialized();
		}
	}

	public bool HasFirstOpenPageRedDot()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 0, 0, 0) == 0;
	}

	public void ReadFirstOpenPageRedDot()
	{
		ActivityController.Instance.RequestReadActivity(this);
		ReadNewLevelRedDot(ENewLevelRedDotDepth.EnterButton);
		if (HasFirstOpenPageRedDot())
		{
			ActivityModel.Instance.SaveActivityData(Id, 0, 0, 0, 1);
			ActivityRoleTowerController.RefreshActivityRedDot();
		}
	}

	public bool HasTeachRedDot()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, 0, 0) == 0;
	}

	public void ClearTeachRedDot()
	{
		if (HasTeachRedDot())
		{
			ActivityModel.Instance.SaveActivityData(Id, 1, 0, 0, 1);
			ActivityRoleTowerController.RefreshActivityRedDot();
		}
	}

	private bool IsUnlockReadInitialized()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 3, 0, 0) == 1;
	}

	private bool IsNewLevelUnread(int levelId)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 2, 0, levelId) == 0;
	}

	private void SaveNewLevelRead(int levelId)
	{
		ActivityModel.Instance.SaveActivityData(Id, 2, 0, levelId, 1);
	}

	private void SaveNewLevelUnread(int levelId)
	{
		ActivityModel.Instance.SaveActivityData(Id, 2, 0, levelId, 0);
		ActivityModel.Instance.SaveActivityData(Id, 6, 0, levelId, 0);
	}

	private int GetNewLevelOuterReadDepth(int levelId)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 6, 0, levelId);
	}

	public void EnsureUnlockReadInitialized()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (IsUnlockReadInitialized())
		{
			return;
		}
		foreach (RoleTowerLevelGroup groupCfg in RoleTowerModel.Instance.GetGroupCfgList())
		{
			RoleTowerLevelGroup current = groupCfg;
			if (current.Type != 2)
			{
				continue;
			}
			foreach (RoleTowerLevel item in RoleTowerModel.Instance.GetLevelCfgListByGroup(current.Id))
			{
				RoleTowerLevel current2 = item;
				RoleTowerLevelData levelState = RoleTowerModel.Instance.GetLevelState(current2.Id);
				if (levelState != null && levelState.IsUnlock && !levelState.IsAllPass)
				{
					SaveNewLevelRead(current2.Id);
				}
			}
		}
		ActivityModel.Instance.SaveActivityData(Id, 3, 0, 0, 1);
	}

	public void OnNewLevelsUnlocked(IReadOnlyList<int> newLevelIds)
	{
		EnsureUnlockReadInitialized();
		foreach (int newLevelId in newLevelIds)
		{
			SaveNewLevelUnread(newLevelId);
		}
		ActivityRoleTowerController.RefreshActivityRedDot();
	}

	public bool HasNewLevelRedDot()
	{
		return HasNewLevelRedDotByDepth(null);
	}

	public bool HasNewLevelRedDot(ENewLevelRedDotDepth depth)
	{
		return HasNewLevelRedDotByDepth((int)depth);
	}

	public void ReadNewLevelRedDot(ENewLevelRedDotDepth depth)
	{
		bool flag = false;
		foreach (int roleLevelId in GetRoleLevelIds())
		{
			if (HasNewLevelRedDot(roleLevelId) && GetNewLevelOuterReadDepth(roleLevelId) < (int)depth)
			{
				ActivityModel.Instance.SaveActivityData(Id, 6, 0, roleLevelId, (int)depth);
				flag = true;
			}
		}
		if (flag)
		{
			ActivityRoleTowerController.RefreshActivityRedDot();
		}
	}

	private bool HasNewLevelRedDotByDepth(int? depth)
	{
		foreach (int roleLevelId in GetRoleLevelIds())
		{
			if (HasNewLevelRedDot(roleLevelId) && (!depth.HasValue || GetNewLevelOuterReadDepth(roleLevelId) < depth.Value))
			{
				return true;
			}
		}
		return false;
	}

	private IEnumerable<int> GetRoleLevelIds()
	{
		foreach (RoleTowerLevelGroup groupCfg in RoleTowerModel.Instance.GetGroupCfgList())
		{
			RoleTowerLevelGroup current = groupCfg;
			if (current.Type != 2)
			{
				continue;
			}
			foreach (RoleTowerLevel item in RoleTowerModel.Instance.GetLevelCfgListByGroup(current.Id))
			{
				RoleTowerLevel current2 = item;
				yield return current2.Id;
			}
		}
	}

	public bool HasNewLevelRedDot(int levelId)
	{
		RoleTowerLevelData levelState = RoleTowerModel.Instance.GetLevelState(levelId);
		if (levelState == null || !levelState.IsUnlock || levelState.IsAllPass)
		{
			return false;
		}
		return IsNewLevelUnread(levelId);
	}

	public void MarkNewLevelRead(int levelId)
	{
		if (HasNewLevelRedDot(levelId))
		{
			SaveNewLevelRead(levelId);
			ActivityRoleTowerController.RefreshActivityRedDot();
		}
	}

	private bool IsNewRecordUnread(int levelId)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 4, 0, levelId) == 2;
	}

	public void OnNewRecord(int levelId)
	{
		if (levelId > 0)
		{
			ActivityModel.Instance.SaveActivityData(Id, 4, 0, levelId, 2);
			ActivityRoleTowerController.RefreshActivityRedDot();
		}
	}

	public void MarkNewRecordRead(int levelId)
	{
		if (HasNewRecordRedDot(levelId))
		{
			ActivityModel.Instance.SaveActivityData(Id, 4, 0, levelId, 1);
			ActivityRoleTowerController.RefreshActivityRedDot();
		}
	}

	public bool HasNewRecordRedDot(int levelId)
	{
		return IsNewRecordUnread(levelId);
	}

	public bool HasAnyNewRecordRedDot()
	{
		foreach (int roleLevelId in GetRoleLevelIds())
		{
			if (IsNewRecordUnread(roleLevelId))
			{
				return true;
			}
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!HasNewLevelRedDot(ENewLevelRedDotDepth.ActivityTab))
		{
			return RoleTowerModel.Instance.HasAnyRedDot();
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		return RoleTowerModel.Instance.IsAllRewardReceived();
	}
}
