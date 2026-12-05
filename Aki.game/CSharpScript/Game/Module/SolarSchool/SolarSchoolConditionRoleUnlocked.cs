using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionRoleUnlocked : ActivityConditionBase
{
	private int RoleId;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		RoleId = p.GetInt("RoleId");
		return true;
	}

	protected override bool OnCheck()
	{
		return SolarSchoolGamePlayModel.Instance.IsConditionRoleUnlocked(RoleId);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolFavorChanged, OnFavorChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolFavorChanged, OnFavorChanged);
	}

	protected override void OnClear()
	{
		RoleId = 0;
	}

	private void OnFavorChanged(int roleId)
	{
		if (roleId == RoleId)
		{
			FinishExecute();
		}
	}
}
