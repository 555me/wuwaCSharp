using System;
using CSharpScript.Game.Module.RoleUi;

public class BattleRoleData
{
	public int ConfigId;

	public int SkinId;

	public int? OnlineIndex;

	public string? PlayerName;

	public int Level;

	public bool IsSelf;

	public bool IsReady;

	public int PlayerId;

	public string? ThirdPartyOnlineId;

	public string Name
	{
		get
		{
			if (KuroSdkController.Instance.NeedShowThirdPartyId())
			{
				string thirdPartyOnlineId = ThirdPartyOnlineId;
				if (thirdPartyOnlineId != null && thirdPartyOnlineId != "")
				{
					return thirdPartyOnlineId;
				}
			}
			return PlayerName;
		}
	}

	public Nullable TrialRoleConfig
	{
		get
		{
			if (ConfigId <= 100000)
			{
				return null;
			}
			RoleConfig instance = RoleConfig.Instance;
			return instance.GetTrialRoleConfigByGroupId(ConfigId) ?? instance.GetTrialRoleConfig(ConfigId);
		}
	}

	public void Init(int playerId, int configId, int skinId, int? onlineIndex, string? playerName, int level, bool isSelf, bool isReady)
	{
		PlayerId = playerId;
		ConfigId = configId;
		SkinId = skinId;
		OnlineIndex = onlineIndex;
		PlayerName = playerName;
		Level = level;
		IsSelf = isSelf;
		IsReady = isReady;
	}

	public void SetReady(bool bReady)
	{
		IsReady = bReady;
	}
}
