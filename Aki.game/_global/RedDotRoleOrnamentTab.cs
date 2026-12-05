using CSharpScript.Game.Common.Event;

public class RedDotRoleOrnamentTab : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RoleOrnamentRedDotRefresh, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RoleOrnamentRedDotRefresh, EventCheckWithUid);
	}

	protected override bool OnCheck(int roleId = 0)
	{
		if (!RoleOrnamentModel.Instance.CheckNewlyAddedOrnamentHasRedDotByRoleId(roleId))
		{
			return RoleOrnamentModel.Instance.CheckNewlyAcquiredOrnamentHasRedDotByRoleId(roleId);
		}
		return true;
	}
}
