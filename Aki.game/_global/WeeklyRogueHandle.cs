using CSharpScript.Game.Common.Event;

public class WeeklyRogueHandle : HudUnitHandleBase
{
	private WeeklyRogueUnit? WeeklyRogueUnit;

	protected override void OnDestroyed()
	{
		DestroyWeeklyRogueUnit();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<bool>(EEventName.WeeklyRogueBurstEnableChange, OnWeeklyRogueBurstEnableChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<bool>(EEventName.WeeklyRogueBurstEnableChange, OnWeeklyRogueBurstEnableChange);
	}

	private void OnWeeklyRogueBurstEnableChange(bool enable)
	{
		if (enable && WeeklyRogueUnit == null)
		{
			NewWeeklyRogueUnit();
		}
		else if (WeeklyRogueUnit != null)
		{
			WeeklyRogueUnit.SetVisible(enable);
		}
	}

	private void NewWeeklyRogueUnit()
	{
		NewHudUnitWithReturn(typeof(WeeklyRogueUnit), "UiView_WeeklyRogueLink", out WeeklyRogueUnit, showAfterCreate: true, (WeeklyRogueUnit _) =>
		{
		});
		WeeklyRogueUnit.SetVisible(bVisible: true);
	}

	private void DestroyWeeklyRogueUnit()
	{
		if (WeeklyRogueUnit != null)
		{
			DestroyHudUnit(WeeklyRogueUnit);
			WeeklyRogueUnit = null;
		}
	}
}
