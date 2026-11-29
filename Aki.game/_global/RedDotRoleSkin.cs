using CSharpScript.Game.Common.Event;

public class RedDotRoleSkin : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RoleSkinRedDotRefresh, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.RoleOrnamentRedDotRefresh, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RoleSkinRedDotRefresh, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.RoleOrnamentRedDotRefresh, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!RoleSkinModel.Instance.HasRoleSkinRedDotByRoleId(uId) && !FlySkinModel.Instance.CheckFlySkinHasRedDot() && !CalabashSkinModel.Instance.CheckCalabashSkinHasRedDotByRoleId(uId) && !RoleOrnamentModel.Instance.CheckNewlyAddedOrnamentHasRedDotByRoleId(uId))
		{
			return RoleOrnamentModel.Instance.CheckNewlyAcquiredOrnamentHasRedDotByRoleId(uId);
		}
		return true;
	}
}
