using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventExecution : LevelEventBase
{
	private int EntityId;

	public LevelEventExecution(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (context.Type != EGeneralContextType.Entity)
		{
			FinishExecute(value: false);
			return;
		}
		EntityContext entityContext = context as EntityContext;
		Entity val = EntitySystem.Instance.Get(entityContext.EntityId.Value);
		if (val == null || !((ObjectBase)val).Valid)
		{
			FinishExecute(value: false);
			return;
		}
		EntityId = entityContext.EntityId.Value;
		HandleExecutionSuccess();
		FinishExecute(value: true);
	}

	private void HandleExecutionSuccess()
	{
		Entity val = EntitySystem.Instance.Get(EntityId);
		if (val != null)
		{
			ExecutionComponent component = val.GetComponent<ExecutionComponent>();
			if (component == null)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "Can not find ExecutionComponent", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				component.StartExecution();
			}
		}
	}

	protected override void OnReset()
	{
		EntityId = 0;
	}
}
