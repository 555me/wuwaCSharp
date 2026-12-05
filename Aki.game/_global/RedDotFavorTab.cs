using CSharpScript.Game.Common.Event;

public class RedDotFavorTab : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int, int>(EEventName.UnLockRoleFavorItem, OnUnLockRoleFavorItem);
		EventSystem.Instance.Add<int>(EEventName.UpdateRoleFavorData, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.UnLockRoleFavorItem, OnUnLockRoleFavorItem);
		EventSystem.Instance.Remove<int>(EEventName.UpdateRoleFavorData, EventCheckWithUid);
	}

	protected override bool OnCheck(int roleId)
	{
		return RoleModel.Instance.GetRoleDataById(roleId)?.GetFavorData().IsExistCanUnlockFavorItem() ?? false;
	}

	private void OnUnLockRoleFavorItem(int roleId, int _)
	{
		EventCheckWithUid(roleId);
	}
}
