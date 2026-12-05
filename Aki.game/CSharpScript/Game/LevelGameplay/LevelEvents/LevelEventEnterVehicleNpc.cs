using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEnterVehicleNpc : LevelEventBase
{
	private EnterNpcVehicle? Params;

	private GeneralContext? Context;

	public LevelEventEnterVehicleNpc(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		Params = (EnterNpcVehicle?)(object)((inParams is EnterNpcVehicle) ? inParams : null);
		Context = context;
		if (Params == null)
		{
			FinishExecute(value: false);
			return;
		}
		_ = Params.Target;
		CreateWaitEntityTask(Params.Target);
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		EnterNpcVehicle val = Params;
		GeneralContext context = Context;
		if (val == null || context == null)
		{
			FinishExecute(value: false);
		}
		else
		{
			ExecuteEnterVehicle(val, context);
		}
	}

	private void ExecuteEnterVehicle(EnterNpcVehicle config, GeneralContext context)
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		Entity val = (Entity)obj;
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(config.Target)?.Entity;
		if (val == null)
		{
			Log.Instance.Error((ELogModule)243, (ELogAuthor)51, "进入载具NPC时无法获取目标乘客", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		BaseVehiclePerformComponent baseVehiclePerformComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseVehiclePerformComponent>() : null);
		if (baseVehiclePerformComponent == null)
		{
			Log.Instance.Error((ELogModule)243, (ELogAuthor)51, "进入载具NPC时获取目标载具实体失败", new ReadOnlySpan<(string, object)>(("TargetVehicle", (object)config.Target)));
			FinishExecute(value: false);
		}
		else
		{
			baseVehiclePerformComponent.TryEnter(val, config.Seat);
			FinishExecute(value: true);
		}
	}
}
