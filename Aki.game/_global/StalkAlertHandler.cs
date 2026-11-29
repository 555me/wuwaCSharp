using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;

public class StalkAlertHandler : IAiAlertTypeHandler
{
	private const float ALERT_THRESHOLD = 1f;

	private readonly IAiAlertTypeContext Context;

	private bool IsAlertState;

	private bool IsFullAlert;

	public StalkAlertHandler(IAiAlertTypeContext context)
	{
		Context = context;
	}

	public void Activate()
	{
		AlertMarkModel.Instance.SetAlertMark(Context.EntityId, EAlertnessType.Stalk);
	}

	public void ProcessAlert()
	{
		float alertValue = Context.GetAlertValue();
		if (IsAlertState)
		{
			if (alertValue < 1f)
			{
				IsAlertState = false;
				IsFullAlert = false;
				EventSystem.Instance.EmitWithTarget(Context.Entity, EEventName.OnStalkAlertLifted);
			}
			else if (alertValue >= 100f && !IsFullAlert)
			{
				EventSystem.Instance.Emit(EEventName.OnStalkFound, Context.EntityId);
				IsFullAlert = true;
			}
		}
		else if (alertValue > 1f)
		{
			IsAlertState = true;
			EventSystem.Instance.EmitWithTarget(Context.Entity, EEventName.OnStalkAlert);
		}
	}

	public void Deactivate()
	{
		AlertMarkModel.Instance.RemoveAlertMark(Context.EntityId, EAlertnessType.Stalk);
		IsAlertState = false;
		IsFullAlert = false;
	}

	public void ResetAlertState()
	{
		IsAlertState = false;
	}
}
