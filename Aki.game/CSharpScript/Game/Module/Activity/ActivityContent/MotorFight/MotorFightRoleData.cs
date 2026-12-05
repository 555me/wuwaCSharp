using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightRoleData
{
	private MotorFightRole Config;

	private bool IsUnLockInternal;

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

	public bool HasRedDot
	{
		get
		{
			if (!IsUnLock || ConditionId == 0)
			{
				return false;
			}
			HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MotorFightRoleClicked);
			if (player == null || !player.Contains(Id))
			{
				return true;
			}
			return false;
		}
	}

	public int Id => Config.Id;

	public string RoleName
	{
		get
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int trialRole = Config.TrialRole;
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(trialRole);
			if (!roleConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)319, (ELogAuthor)72, "摩托战斗角色不存在", new ReadOnlySpan<(string, object)>(("roleId", (object)trialRole)));
				return "";
			}
			RoleInfo value = roleConfig.Value;
			return value.Name;
		}
	}

	public int TrialRoleId => Config.TrialRole;

	public string GenreDesc => Config.GenreDesc;

	public string BuffName => Config.BuffName;

	public string BuffDesc => Config.BuffDesc;

	public string[] BuffDescParams => Config.BuffDescParam();

	public string RoleTexture => Config.RolePicture;

	public int ConditionId => Config.UnlockCondition;

	public string AnimPath => Config.MotorStandAnimPath;

	public MotorFightRoleData(MotorFightRole config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void ReadRedDot()
	{
		if (IsUnLock)
		{
			HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MotorFightRoleClicked);
			if (player != null)
			{
				player.Add(Id);
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorFightRoleClicked, player);
			}
			else
			{
				HashSet<int> value = new HashSet<int> { Id };
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorFightRoleClicked, value);
			}
		}
	}
}
