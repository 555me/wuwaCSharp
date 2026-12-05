using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionEndingUnlocked : ActivityConditionBase
{
	private int EndingId;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		EndingId = p.GetInt("EndingId");
		return true;
	}

	protected override bool OnCheck()
	{
		return SolarSchoolModel.Instance.GetCurrentActivityData()?.IsEndingUnlocked(EndingId) ?? false;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolGalleryUpdate, (Action)OnGalleryUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolGalleryUpdate, (Action)OnGalleryUpdate);
	}

	protected override void OnClear()
	{
		EndingId = 0;
	}

	private void OnGalleryUpdate()
	{
		FinishExecute();
	}
}
