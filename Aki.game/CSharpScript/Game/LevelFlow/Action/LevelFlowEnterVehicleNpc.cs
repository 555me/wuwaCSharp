using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowEnterVehicleNpc : LevelFlowActionBase
{
	private EnterNpcVehicle? Params;

	public LevelFlowEnterVehicleNpc Init(EnterNpcVehicle params_)
	{
		Params = params_;
		return this;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
	}

	protected override void OnExecute()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (Params == null)
		{
			FinishExecute(isSuccess: false);
		}
		else if (Params.Target == 0)
		{
			FinishExecute(isSuccess: false);
		}
		else
		{
			CreateWaitEntityTask(OneOf<List<int>, int>.op_Implicit(Params.Target));
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		if (Params == null)
		{
			FinishExecute(isSuccess: false);
			return;
		}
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
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(Params.Target)?.Entity;
		if (val == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "进入载具NPC时无法获取目标乘客", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		if (worldEntity == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "进入载具NPC时无法获取目标载具", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		BaseVehiclePerformComponent component = ((Entity)worldEntity).GetComponent<BaseVehiclePerformComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "进入载具NPC时获取目标载具实体失败", new ReadOnlySpan<(string, object)>(("TargetVehicle", (object)Params.Target)));
			FinishExecute(isSuccess: false);
			return;
		}
		CharacterDriveVehicleComponent component2 = val.GetComponent<CharacterDriveVehicleComponent>();
		if (component2 == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "进入载具NPC时获取目标载具实体失败", new ReadOnlySpan<(string, object)>(("TargetVehicle", (object)Params.Target)));
			FinishExecute(isSuccess: false);
		}
		else if (component2.IsOnVehicle)
		{
			FinishExecute(isSuccess: true);
		}
		else if (!component.TryEnter(val, Params.Seat))
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "进入载具NPC时尝试进入载具失败", new ReadOnlySpan<(string, object)>(("TargetVehicle", (object)Params.Target)));
			FinishExecute(isSuccess: false);
		}
	}

	private void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(Params.Target)?.Entity;
		if (info.VehicleEntity != null && ((ObjectBase)info.VehicleEntity).Id == ((ObjectBase)(worldEntity?)).Id)
		{
			FinishExecute(isSuccess: true);
		}
	}
}
