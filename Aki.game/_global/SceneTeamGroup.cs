using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class SceneTeamGroup
{
	private int PlayerId;

	private ETeamGroupType GroupType;

	private readonly List<SceneTeamRole> RoleList = new List<SceneTeamRole>();

	private SceneTeamRole? CurrentRole;

	private SceneTeamRole? Mecha;

	public bool IsFixedLocation;

	private ETeamLivingState LivingState;

	public static SceneTeamGroup Create(int playerId, ETeamGroupType type)
	{
		return new SceneTeamGroup
		{
			PlayerId = playerId,
			GroupType = type
		};
	}

	public void Clear()
	{
		GroupType = ETeamGroupType.Default;
		RoleList.Clear();
		LivingState = ETeamLivingState.Unknown;
		CurrentRole = null;
		Mecha = null;
	}

	public ETeamGroupType GetGroupType()
	{
		return GroupType;
	}

	public List<SceneTeamRole> GetRoleList()
	{
		List<SceneTeamRole> list = new List<SceneTeamRole>();
		foreach (SceneTeamRole role in RoleList)
		{
			list.Add(role);
		}
		return list;
	}

	public SceneTeamRole? GetCurrentRole()
	{
		return CurrentRole;
	}

	public bool HasRole(long creatureDataId)
	{
		foreach (SceneTeamRole role in RoleList)
		{
			if (role.CreatureDataId == creatureDataId)
			{
				return true;
			}
		}
		return false;
	}

	public void SetCurrentRole(long creatureDataId)
	{
		foreach (SceneTeamRole role in RoleList)
		{
			if (role.CreatureDataId == creatureDataId)
			{
				CurrentRole = role;
				break;
			}
		}
	}

	public bool SetCurrentRoleByRoleId(int roleId)
	{
		foreach (SceneTeamRole role in RoleList)
		{
			if (role.RoleId == roleId)
			{
				CurrentRole = role;
				return true;
			}
		}
		return false;
	}

	public ETeamLivingState GetLivingState()
	{
		return LivingState;
	}

	public void UpdateLivingState(ETeamLivingState state)
	{
		ETeamLivingState livingState = LivingState;
		LivingState = state;
		if (livingState != state)
		{
			bool p = PlayerId == CreatureModel.Instance.GetPlayerId();
			EventSystem.Instance.Emit(EEventName.OnTeamLivingStateChange, p, GroupType, state, livingState);
		}
	}

	public void Update(IList<SceneTeamRole> groupRoleList, int currentRoleId, ETeamLivingState livingState, bool isFixedLocation)
	{
		RoleList.Clear();
		CurrentRole = null;
		Mecha = null;
		UpdateLivingState(livingState);
		if (groupRoleList.Count <= 0)
		{
			return;
		}
		IsFixedLocation = isFixedLocation;
		foreach (SceneTeamRole groupRole in groupRoleList)
		{
			RoleList.Add(groupRole);
			if (groupRole.RoleId == currentRoleId)
			{
				CurrentRole = groupRole;
			}
		}
	}

	public void AddRoleList(SceneTeamRole[] groupRoleList)
	{
		foreach (SceneTeamRole item in groupRoleList)
		{
			RoleList.Add(item);
		}
	}

	public SceneTeamRole? GetMecha()
	{
		if (Mecha != null)
		{
			return Mecha;
		}
		foreach (SceneTeamRole role in RoleList)
		{
			EntityHandle? entity = CreatureModel.Instance.GetEntity(role.CreatureDataId);
			if (entity != null)
			{
				WorldEntity? entity2 = entity.Entity;
				if (((entity2 == null) ? ((bool?)null) : ((Entity)entity2).GetComponent<CreatureDataComponent>()?.IsMecha()) == true)
				{
					Mecha = role;
					break;
				}
			}
		}
		return Mecha;
	}

	public SceneTeamRole? GetRoleByConfigId(int configId)
	{
		foreach (SceneTeamRole role in RoleList)
		{
			if (role.RoleId == configId)
			{
				return role;
			}
		}
		return null;
	}
}
