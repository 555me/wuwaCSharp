using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

public class WeeklyRoguePreviewRoleData : RoleDataBase
{
	public WeeklyRoguePreviewRoleData(int id)
		: base(id)
	{
	}

	public override bool IsTrialRole()
	{
		return true;
	}

	public override string GetName(int? playerId = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RoleConfig instance = RoleConfig.Instance;
		RoleInfo roleConfig = GetRoleConfig();
		return instance.GetRoleName(roleConfig.Name);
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
}
