using CSharpScript.Game.Module.InstanceDungeon.Define;

public class BattleRoleSlotData
{
	private readonly int PositionInternal;

	private BattleRoleData? RoleDataInternal;

	public BattleRoleData? RoleData => RoleDataInternal;

	public int? RoleConfigId => RoleDataInternal?.ConfigId;

	public bool HasRole => RoleDataInternal != null;

	public int Position => PositionInternal;

	public bool IsProhibit
	{
		get
		{
			BattleTeamModel instance = BattleTeamModel.Instance;
			if (instance.Context.IsMultiInstanceDungeon)
			{
				return false;
			}
			if (instance.IsLeaderSelf)
			{
				int maxLimitRoleCount = instance.Context.MaxLimitRoleCount;
				if (maxLimitRoleCount == 0)
				{
					return false;
				}
				return PositionInternal > maxLimitRoleCount;
			}
			if (!HasRole)
			{
				return true;
			}
			return !RoleDataInternal.IsSelf;
		}
	}

	public bool CanEditRoleSlot
	{
		get
		{
			if (IsProhibit)
			{
				return false;
			}
			if (HasRole)
			{
				return RoleDataInternal.IsSelf;
			}
			return BattleTeamModel.Instance.IsLeaderSelf;
		}
	}

	public BattleRoleSlotData(int position)
	{
		PositionInternal = position;
	}

	public void SetRoleData(BattleRoleData battleRoleData)
	{
		RoleDataInternal = battleRoleData;
	}

	public void SetRoleDataByPrewarInfo(PrewarFormationData prewarFormationData)
	{
		if (RoleDataInternal == null)
		{
			RoleDataInternal = new BattleRoleData();
		}
		RoleDataInternal.Init(prewarFormationData.GetPlayerId(), prewarFormationData.GetConfigId(), prewarFormationData.GetSkinId(), prewarFormationData.GetOnlineNumber(), prewarFormationData.GetPlayerName(), prewarFormationData.GetLevel(), prewarFormationData.IsSelf(), prewarFormationData.GetIsReady());
		RoleDataInternal.ThirdPartyOnlineId = prewarFormationData.GetPlayerOnlineId();
	}

	public void ResetRoleData()
	{
		RoleDataInternal = null;
	}
}
