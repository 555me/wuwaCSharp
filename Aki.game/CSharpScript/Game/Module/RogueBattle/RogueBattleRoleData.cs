namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleRoleData : RoleDataBase
{
	public RogueBattleRoleData(int id)
		: base(id)
	{
	}

	public override bool IsTrialRole()
	{
		return false;
	}

	public override string GetName(int? playerId = null)
	{
		return GetRoleInstanceData().GetName(playerId);
	}

	public override int GetRoleId()
	{
		return Id;
	}

	public override bool IsOnlineRole()
	{
		return false;
	}

	public override bool CanChangeName()
	{
		return false;
	}

	public override int GetRoleCreateTime()
	{
		return 0;
	}

	public override bool GetIsNew()
	{
		return false;
	}

	public override int GetRoleSkinId()
	{
		return GetRoleInstanceData().GetRoleSkinId();
	}

	protected RoleDataBase GetRoleInstanceData()
	{
		return RoleModel.Instance.GetRoleDataById(GetRoleId());
	}
}
