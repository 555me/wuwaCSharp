using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.Common;
using UnrealEngine;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowVehicleMoveWithPathLine : LevelFlowActionBase
{
	private Entity? Entity_;

	private VehicleMoveWithPathLine? Params;

	public LevelFlowVehicleMoveWithPathLine Init(VehicleMoveWithPathLine params_)
	{
		Params = params_;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (Params == null)
		{
			FinishExecute(isSuccess: false);
			return;
		}
		ETargetVehicle type = Params.TargetVehicle.Type;
		if ((int)type != 0)
		{
			if ((int)type == 2)
			{
				ITargetVehicle targetVehicle = Params.TargetVehicle;
				IAppointedVehicle val = (IAppointedVehicle)(object)((targetVehicle is IAppointedVehicle) ? targetVehicle : null);
				CreateWaitEntityTask(OneOf<List<int>, int>.op_Implicit(val.VehicleId));
			}
			else
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "不支持的目标类型", new ReadOnlySpan<(string, object)>(("Type", (object)Params.TargetVehicle.Type)));
			}
		}
		else
		{
			Entity_ = GetVehicleEntityFromPlayerRole();
			ChangeControlState();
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
				Entity_ = (Entity?)(object)CreatureModel.Instance.GetEntityById(((IAppointedVehicle)((config is IAppointedVehicle) ? config : null)).VehicleId)?.Entity;
			}
			else
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "不支持的目标类型", new ReadOnlySpan<(string, object)>(("Type", (object)config.Type)));
			}
		}
		else
		{
			Entity_ = GetVehicleEntityFromPlayerRole();
		}
	}

	private Entity? GetVehicleEntityFromPlayerRole()
	{
		if (Global.BaseCharacter == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "获取玩家载具失败，找不到全局玩家角色", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		Entity entity = ((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity;
		return ((entity != null) ? entity.GetComponent<CharacterDriveVehicleComponent>() : null)?.VehicleEntity;
	}

	private void ChangeControlState()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		if (Entity_ == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "设置载具控制状态失败，无法找到目标实体", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		EVehicleControlType type = Params.ControlType.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				int splineEntityId = Params.SplineEntityId;
				VehicleSplineMoveComponent component = Entity_.GetComponent<VehicleSplineMoveComponent>();
				component?.ResetExtraMoveParams();
				component?.EndSplineMove(splineEntityId);
			}
		}
		else
		{
			IVehicleControlType controlType = Params.ControlType;
			IVehicleEnterPathMove val = (IVehicleEnterPathMove)(object)((controlType is IVehicleEnterPathMove) ? controlType : null);
			int splineEntityId2 = Params.SplineEntityId;
			VehicleSplineMoveComponent component2 = Entity_.GetComponent<VehicleSplineMoveComponent>();
			component2?.SetExtraMoveParams(val.ControlParams);
			component2?.StartSplineMove(splineEntityId2, val.Pattern);
			if (LevelFlowModel.Instance.IsDebug)
			{
				USplineComponent splineComponent = GameSplineModel.Instance.LoadAndGetSplineComponent(splineEntityId2, ((ObjectBase)Entity_).Id, EIdType.EntityId);
				DrawDebugInfo(splineComponent, val.Pattern.MaxOffsetDistance.GetValueOrDefault());
			}
		}
		FinishExecute(isSuccess: true);
	}

	protected override void LogExecuteInfo()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("ControlType", Params.ControlType.Type);
		buffer[3] = ("SplineEntityId", Params.SplineEntityId);
		instance.Info((ELogModule)278, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void DrawDebugInfo(USplineComponent splineComponent, float radius)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		float splineLength = splineComponent.GetSplineLength();
		for (float num = 0f; num <= splineLength; num += 100f)
		{
			Nullable val = ((splineComponent != null) ? new Nullable(splineComponent.D_GetLocationAtDistanceAlongSpline(num, (ESplineCoordinateSpace)1)) : ((Nullable)null));
			Nullable val2 = ((splineComponent != null) ? new Nullable(splineComponent.D_GetDirectionAtDistanceAlongSpline(num, (ESplineCoordinateSpace)1)) : ((Nullable)null));
			FVectorDouble valueOrDefault = val2.GetValueOrDefault();
			valueOrDefault.Normalize(9.99999993922529E-09);
			Nullable val3 = val;
			Nullable val4 = val;
			Nullable val5 = val2;
			double num2 = 100.0;
			Nullable val6;
			if (!val5.HasValue)
			{
				val6 = null;
			}
			else
			{
				valueOrDefault = val5.GetValueOrDefault();
				val6 = (ref valueOrDefault) * num2;
			}
			Nullable val7 = val6;
			Nullable val8;
			if (!(val4.HasValue & val7.HasValue))
			{
				val8 = null;
			}
			else
			{
				FVectorDouble valueOrDefault2 = val4.GetValueOrDefault();
				FVectorDouble valueOrDefault3 = val7.GetValueOrDefault();
				val8 = (ref valueOrDefault2) + (ref valueOrDefault3);
			}
			Nullable val9 = val8;
			UKismetSystemLibrary.D_DrawDebugCylinder((UObject)(object)GlobalData.World, val3.GetValueOrDefault(), val9.GetValueOrDefault(), radius, 16, (Nullable)new FLinearColor(0f, 1f, 0f, 1f), 60f, 1f);
		}
	}
}
