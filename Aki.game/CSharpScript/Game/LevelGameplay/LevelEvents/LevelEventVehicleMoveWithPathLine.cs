using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventVehicleMoveWithPathLine(int id) : LevelEventBase(id)
{
	private const float CHECK_BASE_CHARACTER_INTERVAL = 500f;

	private Entity? Entity;

	private VehicleMoveWithPathLine? Params;

	private TimerHandle? DelayExecuteHandle;

	private readonly List<(ActionParams, GeneralContext)> DelayExecuteList = new List<(ActionParams, GeneralContext)>();

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Invalid comparison between Unknown and I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		Params = (VehicleMoveWithPathLine?)(object)((inParams is VehicleMoveWithPathLine) ? inParams : null);
		if (Params == null)
		{
			FinishExecute(value: false);
			return;
		}
		ETargetVehicle type = Params.TargetVehicle.Type;
		switch ((int)type)
		{
		case 0:
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
			{
				DelayExecuteList.Add((inParams, context));
				if (DelayExecuteHandle == null)
				{
					DelayExecuteHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnRefreshBaseCharacter, 500f, 1f, (Stat)null, (string)null, true);
				}
			}
			else
			{
				Entity = GetVehicleEntityFromPlayerRole();
				if (Entity == null && (int)Params.ControlType.Type == 1)
				{
					FinishExecute(value: true);
				}
				else
				{
					ChangeControlState();
				}
			}
			break;
		}
		case 2:
		{
			ITargetVehicle targetVehicle = Params.TargetVehicle;
			CreateWaitEntityTask(((IAppointedVehicle)((targetVehicle is IAppointedVehicle) ? targetVehicle : null)).VehicleId);
			break;
		}
		case 3:
			Entity = GetVehicleEntityFromTrigger(context);
			ChangeControlState();
			break;
		default:
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "不支持的目标类型", new ReadOnlySpan<(string, object)>(("Type", (object)Params.TargetVehicle.Type)));
			FinishExecute(value: false);
			break;
		}
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		GetTargetVehicleEntity(Params.TargetVehicle);
		ChangeControlState();
	}

	private void GetTargetVehicleEntity(ITargetVehicle config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ETargetVehicle type = config.Type;
		if ((int)type != 0)
		{
			if ((int)type == 2)
			{
				Entity = (Entity?)(object)CreatureModel.Instance.GetEntityByPbDataId(((IAppointedVehicle)((config is IAppointedVehicle) ? config : null)).VehicleId)?.Entity;
			}
			else
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "不支持的目标类型", new ReadOnlySpan<(string, object)>(("Type", (object)config.Type)));
			}
		}
		else
		{
			Entity = GetVehicleEntityFromPlayerRole();
		}
	}

	private Entity? GetVehicleEntityFromPlayerRole()
	{
		if (Global.BaseCharacter == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "获取玩家载具失败，找不到全局玩家角色", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		Entity val = ((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity.GetComponent<CharacterDriveVehicleComponent>()?.VehicleEntity;
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)122, (ELogAuthor)51, "获取玩家载具失败，玩家当前表现上并未乘坐载具", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return val;
	}

	private Entity? GetVehicleEntityFromTrigger(GeneralContext context)
	{
		if (context.Type != EGeneralContextType.Trigger)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Type", context.Type);
			buffer[1] = ("SubType", context.SubType);
			instance.Error((ELogModule)122, (ELogAuthor)51, "获取载具失败，尝试从非触发器获取触发实体对象", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		TriggerContext triggerContext = context as TriggerContext;
		if (!triggerContext.OtherEntityId.HasValue)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "获取载具失败，触发器实体ID不合法", new ReadOnlySpan<(string, object)>(("EntityId", (object)triggerContext.OtherEntityId)));
			return null;
		}
		Entity val = EntitySystem.Instance.Get(triggerContext.OtherEntityId.GetValueOrDefault());
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "获取载具失败，无法获取实体对象", new ReadOnlySpan<(string, object)>(("EntityId", (object)triggerContext.OtherEntityId)));
		}
		return val;
	}

	private void ChangeControlState()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		if (Entity == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "设置载具控制状态失败，无法找到目标实体", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		EVehicleControlType type = Params.ControlType.Type;
		if ((int)type != 0)
		{
			if ((int)type != 1)
			{
				FinishExecute(value: false);
				return;
			}
			int splineEntityId = Params.SplineEntityId;
			VehicleSplineMoveComponent component = Entity.GetComponent<VehicleSplineMoveComponent>();
			component?.ResetExtraMoveParams();
			component?.EndSplineMove(splineEntityId);
		}
		else
		{
			int splineEntityId2 = Params.SplineEntityId;
			VehicleSplineMoveComponent component2 = Entity.GetComponent<VehicleSplineMoveComponent>();
			if (component2 != null)
			{
				IVehicleControlType controlType = Params.ControlType;
				component2.SetExtraMoveParams(((IVehicleEnterPathMove)((controlType is IVehicleEnterPathMove) ? controlType : null)).ControlParams);
			}
			if (component2 != null)
			{
				IVehicleControlType controlType2 = Params.ControlType;
				component2.StartSplineMove(splineEntityId2, ((IVehicleEnterPathMove)((controlType2 is IVehicleEnterPathMove) ? controlType2 : null)).Pattern);
			}
		}
		FinishExecute(value: true);
	}

	private void OnRefreshBaseCharacter(float delta)
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
		{
			return;
		}
		TimerSystem.GameplayTimeInstance.Remove(DelayExecuteHandle);
		DelayExecuteHandle = null;
		foreach (var delayExecute in DelayExecuteList)
		{
			ExecuteNew(delayExecute.Item1, delayExecute.Item2);
		}
		DelayExecuteList.Clear();
	}
}
