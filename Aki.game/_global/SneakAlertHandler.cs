using CSharpScript.Game.Module.BattleUi.Views;

public class SneakAlertHandler : IAiAlertTypeHandler
{
	private const float ALERT_THRESHOLD = 1f;

	private readonly IAiAlertTypeContext Context;

	private int ShowUiFrameCount = 5;

	private bool IsInFight;

	private bool IsAlertState;

	public SneakAlertHandler(IAiAlertTypeContext context)
	{
		Context = context;
	}

	public void ProcessAlert()
	{
		if (IsInFight)
		{
			return;
		}
		float alertValue = Context.GetAlertValue();
		if (alertValue > 1f && !IsAlertState)
		{
			if (ShowUiFrameCount-- <= 0)
			{
				ShowUiFrameCount = 5;
				IsAlertState = true;
				AlertMarkModel.Instance.SetAlertMark(Context.EntityId, EAlertnessType.Sneak);
			}
		}
		else if (alertValue < 1f)
		{
			if (IsAlertState)
			{
				IsAlertState = false;
				AlertMarkModel.Instance.RemoveAlertMark(Context.EntityId, EAlertnessType.Sneak);
			}
			ShowUiFrameCount = 5;
		}
	}

	public void Deactivate()
	{
		AlertMarkModel.Instance.RemoveAlertMark(Context.EntityId, EAlertnessType.Sneak);
		ShowUiFrameCount = 5;
		IsAlertState = false;
	}

	public void ResetAlertState()
	{
		IsAlertState = false;
	}

	public bool ShouldSetMaxAlertOnEnterFight()
	{
		return true;
	}

	public void FightStateChanged(bool inFight, bool enteredFightBeforeMaxAlert)
	{
		IsInFight = inFight;
		if (enteredFightBeforeMaxAlert && IsInFight)
		{
			IsAlertState = true;
			ShowUiFrameCount = 5;
		}
	}
}
