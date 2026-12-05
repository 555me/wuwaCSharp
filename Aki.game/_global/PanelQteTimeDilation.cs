using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;

public class PanelQteTimeDilation
{
	private float WorldTimeDilation;

	private Number EntityTimeDilation = Number.op_Implicit(0);

	private EntityHandle? EntityHandle;

	private int TimeScaleId;

	private const int MAX_TIME_SCALE_TIME = 20;

	private const int TIME_SCALE_PRIORITY = 100;

	public void Init()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		WorldTimeDilation = 1f;
		EntityTimeDilation = Number.op_Implicit(1);
	}

	public void Clear()
	{
	}

	public void Start(PanelQteContext context)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		WorldTimeDilation = context.Config.WorldTimeDilation;
		if (WorldTimeDilation >= 1f || WorldTimeDilation < 0f)
		{
			WorldTimeDilation = 1f;
		}
		else if (GameModeModel.Instance.IsMulti)
		{
			EntityTimeDilation = Number.op_Implicit(WorldTimeDilation);
			WorldTimeDilation = 1f;
			EntityHandle = SceneTeamModel.Instance.GetCurrentEntity;
			EntityHandle? entityHandle = EntityHandle;
			if (entityHandle != null && entityHandle.IsInit)
			{
				PawnTimeScaleComponent component = ((Entity)EntityHandle.Entity).GetComponent<PawnTimeScaleComponent>();
				if (component != null)
				{
					TimeScaleId = component.SetTimeScale(100, Number.op_Implicit(EntityTimeDilation), null, 20f, ETimeScaleSourceType.PanelQte);
				}
			}
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.UpdatePanelQteWorldTimeDilation, WorldTimeDilation);
		}
	}

	public void Stop()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (WorldTimeDilation != 1f)
		{
			WorldTimeDilation = 1f;
			EventSystem.Instance.Emit(EEventName.UpdatePanelQteWorldTimeDilation, WorldTimeDilation);
		}
		if (EntityTimeDilation != Number.op_Implicit(1))
		{
			EntityTimeDilation = Number.op_Implicit(1);
			EntityHandle? entityHandle = EntityHandle;
			if (entityHandle != null && entityHandle.IsInit && TimeScaleId > 0)
			{
				((Entity)EntityHandle.Entity).GetComponent<PawnTimeScaleComponent>()?.RemoveTimeScale(TimeScaleId);
			}
			EntityHandle = null;
			TimeScaleId = 0;
		}
	}

	public Number GetWorldTimeDilation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Number.op_Implicit(WorldTimeDilation);
	}

	public Number GetEntityTimeDilation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return EntityTimeDilation;
	}

	public PanelQteTimeDilation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
	}
}
