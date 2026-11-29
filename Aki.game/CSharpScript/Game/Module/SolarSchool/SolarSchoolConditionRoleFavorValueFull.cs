using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionRoleFavorValueFull : ActivityConditionBase
{
	private int RoleId;

	private int FavorLevel;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		RoleId = p.GetInt("RoleId");
		FavorLevel = p.GetInt("FavorLevel");
		return true;
	}

	protected override bool OnCheck()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (instance.GetConditionFavorLevel(RoleId) + 1 == FavorLevel)
		{
			return instance.IsConditionFavorValueFull(RoleId);
		}
		return false;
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
		FavorLevel = 0;
	}

	private void OnFavorChanged(int roleId)
	{
		if (roleId == RoleId)
		{
			FinishExecute();
		}
	}
}
