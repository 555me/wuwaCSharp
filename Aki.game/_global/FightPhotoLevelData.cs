using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;

public class FightPhotoLevelData
{
	private PhotoFightActivity Config;

	private List<int> RoleIdList = new List<int>();

	private FightPhotoLevelGroupData LevelGroupDataInternal;

	private bool IsUnLockInternal;

	private bool IsFinishedInternal;

	public bool IsUnLock
	{
		get
		{
			if (LevelGroupData.IsUnLock)
			{
				return IsUnLockInternal;
			}
			return false;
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

	public FightPhotoLevelGroupData LevelGroupData
	{
		get
		{
			return LevelGroupDataInternal;
		}
		set
		{
			LevelGroupDataInternal = value;
		}
	}

	public bool HasRedDot
	{
		get
		{
			if (!IsUnLock || IsFinished)
			{
				return false;
			}
			return !(LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.FightPhotoLevelRedDot) ?? new HashSet<int>()).Contains(LevelId);
		}
	}

	public int LevelId => Config.Id;

	public string Name => Config.LevelName;

	public string LevelSimpleName => Config.LevelSimpleName;

	public string PreLevelName
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ConfigPhotoFightActivityById.GetConfig(Config.PreInstId, true);
			if (config.HasValue)
			{
				PhotoFightActivity value = config.Value;
				return value.LevelName;
			}
			return string.Empty;
		}
	}

	public bool IsDifficulty => Config.IsDifficulty;

	public string RoleBigTexture => Config.RoleBigTexture;

	public string[] TaskTargetText => Config.TaskDescriptionText();

	public Span<int> TrialRoleList => Config.GetTrailRoleBytes();

	public int InstanceId => Config.InstId;

	public string NpcHeadIcon => Config.NpcHeadIcon;

	public string NpcDialogue => Config.NpcDialogue;

	public int LoadingId => Config.LoadingId;

	public List<int> TargetRoles => new List<int>(Config.TargetRoles());

	public FightPhotoLevelData(PhotoFightActivity config)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void SetRoleIdList(List<int> roleIdList)
	{
		if (roleIdList.Count == 0)
		{
			RoleIdList = new List<int>(Config.PreSelectRoleList());
		}
		else
		{
			RoleIdList = roleIdList;
		}
	}

	public List<int> GetRoleIdList()
	{
		return RoleIdList;
	}

	public List<int> GetRoleIdListIncludeZero()
	{
		List<int> list = new List<int>(RoleIdList);
		while (list.Count < 3)
		{
			list.Add(0);
		}
		return list;
	}

	public void ReadRedDot()
	{
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.FightPhotoLevelRedDot) ?? new HashSet<int>();
		hashSet.Add(LevelId);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.FightPhotoLevelRedDot, hashSet);
	}
}
