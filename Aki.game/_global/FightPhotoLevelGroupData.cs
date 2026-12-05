using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

public class FightPhotoLevelGroupData
{
	private PhotoFightActivityGroup Config;

	private readonly List<FightPhotoLevelData> FightPhotoLevelList = new List<FightPhotoLevelData>();

	private long UnlockTimeInterval;

	private readonly List<int> TargetRoleIdListInternal = new List<int>();

	public Span<int> LevelIdList => Config.GetDifficultyBytes();

	public List<FightPhotoLevelData> LevelDataList => FightPhotoLevelList;

	public long UnlockTime
	{
		get
		{
			return UnlockTimeInterval;
		}
		set
		{
			UnlockTimeInterval = value / TimeUtil.Instance.InverseMillisecond;
		}
	}

	public bool IsUnLock => IsReachUnlockTime();

	public bool IsFinished
	{
		get
		{
			foreach (FightPhotoLevelData fightPhotoLevel in FightPhotoLevelList)
			{
				if (!fightPhotoLevel.IsFinished)
				{
					return false;
				}
			}
			return true;
		}
	}

	public FightPhotoLevelData FirstUnFinishedLevelData
	{
		get
		{
			FightPhotoLevelData fightPhotoLevelData = null;
			int i = 0;
			for (int count = FightPhotoLevelList.Count; i < count; i++)
			{
				FightPhotoLevelData fightPhotoLevelData2 = FightPhotoLevelList[i];
				if (fightPhotoLevelData2.IsUnLock && !fightPhotoLevelData2.IsFinished)
				{
					fightPhotoLevelData = fightPhotoLevelData2;
					break;
				}
			}
			if (fightPhotoLevelData == null)
			{
				int j = 0;
				for (int count2 = FightPhotoLevelList.Count; j < count2; j++)
				{
					FightPhotoLevelData fightPhotoLevelData3 = FightPhotoLevelList[j];
					if (!fightPhotoLevelData3.IsUnLock)
					{
						fightPhotoLevelData = fightPhotoLevelData3;
						break;
					}
				}
			}
			if (fightPhotoLevelData == null && FightPhotoLevelList.Count > 0)
			{
				fightPhotoLevelData = FightPhotoLevelList[FightPhotoLevelList.Count - 1];
			}
			return fightPhotoLevelData;
		}
	}

	public bool HasRedDot
	{
		get
		{
			foreach (FightPhotoLevelData fightPhotoLevel in FightPhotoLevelList)
			{
				if (fightPhotoLevel.HasRedDot)
				{
					return true;
				}
			}
			return false;
		}
	}

	public int Id => Config.Id;

	public int SortId => Config.SortId;

	public string ThemeName => Config.ThemeName;

	public string RoleTextureLight => Config.RoleTextureLight;

	public string RoleTextureDark => Config.RoleTextureDark;

	public string NumTexture => Config.NumSprite;

	public string NumTexture2 => Config.NumTextureAdd;

	public string TargetRoleName
	{
		get
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			if (TargetRoleIdListInternal.Count > 1)
			{
				return Config.TargetRoleListName;
			}
			if (TargetRoleIdListInternal.Count == 0)
			{
				return string.Empty;
			}
			int num = TargetRoleIdListInternal[0];
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(num);
			if (!roleConfig.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("levelGroupId", Config.Id);
				buffer[1] = ("roleId", num);
				instance.Error((ELogModule)291, (ELogAuthor)72, "关卡组拍照目标不存在", (ReadOnlySpan<(string, object)>)buffer);
				return string.Empty;
			}
			RoleInfo value = roleConfig.Value;
			return value.Name;
		}
	}

	public List<int> TargetRoleIds => TargetRoleIdListInternal;

	public FightPhotoLevelGroupData(PhotoFightActivityGroup config)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void PushFightPhotoLevel(FightPhotoLevelData level)
	{
		FightPhotoLevelList.Add(level);
		foreach (int targetRole in level.TargetRoles)
		{
			if (!TargetRoleIdListInternal.Contains(targetRole))
			{
				TargetRoleIdListInternal.Add(targetRole);
			}
		}
	}

	public bool IsReachUnlockTime()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (UnlockTimeInterval == 0L)
		{
			return true;
		}
		return (double)UnlockTime < serverTime;
	}
}
