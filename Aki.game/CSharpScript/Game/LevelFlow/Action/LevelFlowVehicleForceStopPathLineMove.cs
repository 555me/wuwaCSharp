using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowVehicleForceStopPathLineMove : LevelFlowActionBase
{
	private Nullable Type;

	private int? EntityId;

	public LevelFlowVehicleForceStopPathLineMove Init(ETargetVehicle type, int? entityId = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Type = type;
		EntityId = entityId;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Entity targetVehicleEntity = GetTargetVehicleEntity(Type.Value, EntityId);
		if (targetVehicleEntity == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Type", Type);
			buffer[1] = ("EntityId", EntityId);
			instance.Error((ELogModule)278, (ELogAuthor)59, "目标实体不存在", (ReadOnlySpan<(string, object)>)buffer);
			FinishExecute(isSuccess: true);
		}
		else
		{
			targetVehicleEntity.GetComponent<VehicleSplineMoveComponent>()?.ForceStopSplineMove();
			FinishExecute(isSuccess: true);
		}
	}

	private Entity? GetTargetVehicleEntity(ETargetVehicle type, int? entityId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type != 0)
		{
			if ((int)type == 2)
			{
				if (!entityId.HasValue)
				{
					Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "目标类型为Appointed时，entityId不能为空", default(ReadOnlySpan<(string, object)>));
					return null;
				}
				return (Entity?)(object)CreatureModel.Instance.GetEntityByPbDataId(entityId.Value)?.Entity;
			}
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "不支持的目标类型", new ReadOnlySpan<(string, object)>(("Type", (object)type)));
			return null;
		}
		return GetVehicleEntityFromPlayerRole();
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
}
