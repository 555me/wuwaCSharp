using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.World.Controller;

[Controller(0)]
public class SyncSplineMoveController : ControllerBase
{
	private readonly Dictionary<MoveStatus, string> SplineMoveStatusLogString = new Dictionary<MoveStatus, string>
	{
		[(MoveStatus)2] = "中断",
		[(MoveStatus)1] = "运行",
		[(MoveStatus)0] = "停止",
		[(MoveStatus)3] = "切换"
	};

	private const int WAIT_ENTITY_TIMEOUT = 60000;

	private static SyncSplineMoveController? _Instance;

	public static SyncSplineMoveController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)19802, (Action<IMessage, CallbackStatus>)OnMoveSplineStatusNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)19802);
		return true;
	}

	private void OnMoveSplineStatusNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		MoveSplineStatusNotify data = (MoveSplineStatusNotify)msg;
		if (data == null)
		{
			return;
		}
		long creatureId = MathUtils.Instance.LongToNumber(data.EntityId);
		WaitEntityTask.Create("MoveSplineStatusNotify", creatureId, (bool? waitResult) =>
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			if (waitResult != true)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("CreatureId", creatureId);
				buffer[1] = ("SplineId", data.SplineEntityId);
				buffer[2] = ("Status", SplineMoveStatusLogString[data.MoveStatus]);
				instance.Error((ELogModule)85, (ELogAuthor)40, "[MoveSplineStatusNotify] 实体等待出错", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				EntityHandle entity = CreatureModel.Instance.GetEntity(creatureId);
				if (entity == null || !entity.Valid)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("CreatureId", creatureId);
					buffer2[1] = ("SplineId", data.SplineEntityId);
					buffer2[2] = ("Status", SplineMoveStatusLogString[data.MoveStatus]);
					instance2.Error((ELogModule)85, (ELogAuthor)40, "[MoveSplineStatusNotify] 无法获取对应实体", (ReadOnlySpan<(string, object)>)buffer2);
				}
				else if (entity == null || !entity.IsInit)
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
					buffer3[0] = ("CreatureId", creatureId);
					buffer3[1] = ("SplineId", data.SplineEntityId);
					buffer3[2] = ("Status", SplineMoveStatusLogString[data.MoveStatus]);
					instance3.Error((ELogModule)85, (ELogAuthor)40, "[MoveSplineStatusNotify] 实体未初始化", (ReadOnlySpan<(string, object)>)buffer3);
				}
				else
				{
					RecvSyncSplineMoveStatus((Entity)(object)entity.Entity, data);
				}
			}
		}, 60000, checkExist: true, waitUntil: true);
	}

	private void RecvSyncSplineMoveStatus(Entity entity, MoveSplineStatusNotify data)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		Nullable val = entity.GetComponent<CreatureDataComponent>()?.GetEntityType();
		if (!val.HasValue)
		{
			return;
		}
		EEntityType valueOrDefault = val.GetValueOrDefault();
		if ((int)valueOrDefault != 5)
		{
			if ((int)valueOrDefault == 10)
			{
				RecvSyncVehicleSplineMoveStatus(entity, data);
			}
		}
		else
		{
			RecvSyncSceneItemSplineMoveStatus(entity, data);
		}
	}

	private void RecvSyncSceneItemSplineMoveStatus(Entity entity, MoveSplineStatusNotify data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		SceneItemMoveComponent component = entity.GetComponent<SceneItemMoveComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			MoveStatus moveStatus = data.MoveStatus;
			switch ((int)moveStatus)
			{
			case 1:
				component.OnRecvSyncSplineMoving(data.SplineEntityId, data.MoveSplineConfig, data.SceneItemRuntimeData);
				break;
			case 0:
				component.OnRecvSyncSplineStop(data.SplineEntityId, data.MoveSplineConfig, data.SceneItemRuntimeData);
				break;
			case 2:
				component.OnRecvSyncSplineInterrupt(data.SplineEntityId, data.MoveSplineConfig, data.SceneItemRuntimeData);
				break;
			case 3:
				component.OnRecvSyncSplineSwitch(data.SplineEntityId, data.MoveSplineConfig, data.SceneItemRuntimeData);
				break;
			}
		}
	}

	public void SendSyncSceneItemSplineMoveRunning(long creatureDataId, int splineId, float? curDistanceAlongSpline, IVector curPos, IRotator? curRot)
	{
		if (!Net.Instance.IsServerConnected())
		{
			return;
		}
		SceneItemMoveSplineRequest val = SceneItemMoveSplineRequest.Create();
		val.EntityId = creatureDataId;
		val.SplineEntityId = splineId;
		val.MoveStatus = (MoveStatus)1;
		val.RuntimeData = SceneItemSplineRuntimeData.Create();
		val.RuntimeData.DistanceAlongPath = curDistanceAlongSpline ?? (-1f);
		val.RuntimeData.CurPos = Vector.Create();
		val.RuntimeData.CurPos.X = (float)((IVector2D)curPos).X;
		val.RuntimeData.CurPos.Y = (float)((IVector2D)curPos).Y;
		val.RuntimeData.CurPos.Z = (float)curPos.Z;
		if (curRot != null)
		{
			val.RuntimeData.CurRot = Rotator.Create();
			val.RuntimeData.CurRot.Roll = curRot.Roll;
			val.RuntimeData.CurRot.Pitch = curRot.Pitch;
			val.RuntimeData.CurRot.Yaw = curRot.Yaw;
		}
		Net.Instance.Call((ERequestMessageId)26731, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			SceneItemMoveSplineResponse val2 = (SceneItemMoveSplineResponse)msg;
			if (val2 == null || (int)val2.ErrorCode != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("CreatureDataId", creatureDataId);
				buffer[1] = ("SplineId", splineId);
				buffer[2] = ("ErrorCode", (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				instance.Error((ELogModule)76, (ELogAuthor)40, "[SyncSplineMoveController.SendSyncSceneItemSplineMoveRunning] 发送同步场景物件样条移动运行中信息: 失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 0);
	}

	public void SendSyncSceneItemSplineMoveEnd(long creatureDataId, int splineId, float? curDistanceAlongSpline, IVector curPos, IRotator? curRot, bool isInterrupt)
	{
		if (!Net.Instance.IsServerConnected())
		{
			return;
		}
		SceneItemMoveSplineRequest val = SceneItemMoveSplineRequest.Create();
		val.EntityId = creatureDataId;
		val.SplineEntityId = splineId;
		val.MoveStatus = (MoveStatus)(isInterrupt ? 2 : 0);
		val.RuntimeData = SceneItemSplineRuntimeData.Create();
		val.RuntimeData.DistanceAlongPath = curDistanceAlongSpline ?? (-1f);
		val.RuntimeData.CurPos = Vector.Create();
		val.RuntimeData.CurPos.X = (float)((IVector2D)curPos).X;
		val.RuntimeData.CurPos.Y = (float)((IVector2D)curPos).Y;
		val.RuntimeData.CurPos.Z = (float)curPos.Z;
		if (curRot != null)
		{
			val.RuntimeData.CurRot = Rotator.Create();
			val.RuntimeData.CurRot.Roll = curRot.Roll;
			val.RuntimeData.CurRot.Pitch = curRot.Pitch;
			val.RuntimeData.CurRot.Yaw = curRot.Yaw;
		}
		Net.Instance.Call((ERequestMessageId)26731, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			SceneItemMoveSplineResponse val2 = (SceneItemMoveSplineResponse)msg;
			if (val2 == null || (int)val2.ErrorCode != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("CreatureDataId", creatureDataId);
				buffer[1] = ("SplineId", splineId);
				buffer[2] = ("ErrorCode", (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				instance.Error((ELogModule)76, (ELogAuthor)40, "[SyncSplineMoveController.SendSyncSceneItemSplineMoveEnd] 发送同步场景物件样条移动中断/结束信息: 失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 0);
	}

	public void SendSyncSceneItemSplineMoveSwitch(long creatureDataId, int newSplineId, MoveSplineConfig newMoveSplineConfig, IVector curPos, IRotator? curRot)
	{
		if (!Net.Instance.IsServerConnected())
		{
			return;
		}
		SceneItemMoveSplineRequest val = SceneItemMoveSplineRequest.Create();
		val.EntityId = creatureDataId;
		val.SplineEntityId = newSplineId;
		val.MoveStatus = (MoveStatus)3;
		val.MoveSplineConfig = newMoveSplineConfig;
		val.RuntimeData = SceneItemSplineRuntimeData.Create();
		val.RuntimeData.DistanceAlongPath = -1f;
		val.RuntimeData.CurPos = Vector.Create();
		val.RuntimeData.CurPos.X = (float)((IVector2D)curPos).X;
		val.RuntimeData.CurPos.Y = (float)((IVector2D)curPos).Y;
		val.RuntimeData.CurPos.Z = (float)curPos.Z;
		if (curRot != null)
		{
			val.RuntimeData.CurRot = Rotator.Create();
			val.RuntimeData.CurRot.Roll = curRot.Roll;
			val.RuntimeData.CurRot.Pitch = curRot.Pitch;
			val.RuntimeData.CurRot.Yaw = curRot.Yaw;
		}
		Net.Instance.Call((ERequestMessageId)26731, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			SceneItemMoveSplineResponse val2 = (SceneItemMoveSplineResponse)msg;
			if (val2 == null || (int)val2.ErrorCode != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("CreatureDataId", creatureDataId);
				buffer[1] = ("NewSplineId", newSplineId);
				buffer[2] = ("ErrorCode", (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				instance.Error((ELogModule)76, (ELogAuthor)40, "[SyncSplineMoveController.SendSyncSceneItemSplineMoveSwitch] 发送同步场景物件样条移动切换样条信息: 失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 0);
	}

	private void RecvSyncVehicleSplineMoveStatus(Entity entity, MoveSplineStatusNotify data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		MoveStatus moveStatus = data.MoveStatus;
		switch ((int)moveStatus)
		{
		case 1:
			SyncVehicleMoveAlongPath(entity, data.SplineEntityId);
			break;
		case 0:
		case 2:
			SyncVehicleStopMove(entity);
			break;
		}
	}

	private void SendSyncVehicleSplineMoveEndRequest(Entity entity, int splineId, bool bInterrupt)
	{
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)entity).Id);
			buffer[1] = ("SplineId", splineId);
			buffer[2] = ("IsInterrupt", bInterrupt);
			instance.Error((ELogModule)85, (ELogAuthor)51, "[SyncSplineMoveController.MoveSplineStatusNotify] 结束时无法获取对应实体CreatureData", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			long creatureDataId = component.GetCreatureDataId();
			StopMoveSplineRequest val = StopMoveSplineRequest.Create();
			val.EntityId = MathUtils.Instance.NumberToLong(creatureDataId);
			val.SplineEntityId = splineId;
			val.IsInterrupt = bInterrupt;
			Net.Instance.Call((ERequestMessageId)23489, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
		}
	}

	public void SyncVehicleMoveAlongPath(Entity entity, int splineId)
	{
		VehicleMoveComponent component = entity.GetComponent<VehicleMoveComponent>();
		if (component != null)
		{
			int movingSplineId = component.GetMovingSplineId();
			if (movingSplineId != 0 && movingSplineId != splineId)
			{
				component.StopMove();
			}
			component.MoveAlongPath(new IMoveVehicleConfig
			{
				SplineId = splineId,
				StartFromNearest = true,
				OnMoveEndHandle = OnMoveEndWrapper
			});
		}
		void OnMoveEndWrapper(bool result)
		{
			if (result)
			{
				SendSyncVehicleSplineMoveEndRequest(entity, splineId, bInterrupt: false);
			}
		}
	}

	public void SyncVehicleStopMove(Entity entity)
	{
		entity.GetComponent<VehicleMoveComponent>()?.StopMove();
	}

	public static SyncSplineMoveController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new SyncSplineMoveController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SyncSplineMoveController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
