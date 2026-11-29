using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;

public class EavesdropAlertHandler : IAiAlertTypeHandler
{
	private readonly IAiAlertTypeContext Context;

	public EavesdropAlertHandler(IAiAlertTypeContext context)
	{
		Context = context;
	}

	public void Activate()
	{
		AlertMarkModel.Instance.SetAlertMark(Context.EntityId, EAlertnessType.Eavesdrop);
	}

	public void ProcessAlert()
	{
		if (Context.GetAlertValue() >= 100f)
		{
			EventSystem.Instance.Emit(EEventName.OnEavesdropFound, Context.EntityId);
		}
	}

	public float GetSquaredAlertDistanceLimitWhenNoDecay()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		AiAlert config = Context.Config;
		if (!(config.MaxDist > 0f))
		{
			return 0f;
		}
		MathUtils instance = MathUtils.Instance;
		config = Context.Config;
		return (float)instance.Square((double)config.MaxDist);
	}

	public void Deactivate()
	{
		AlertMarkModel.Instance.RemoveAlertMark(Context.EntityId, EAlertnessType.Eavesdrop);
	}
}
