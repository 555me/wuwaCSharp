using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.Protocol.Debug;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Net;
using CSharpScript.Game.World.Define;
using Google.Protobuf;
using UnrealEngine;

public class AoiController : ControllerBase
{
	private TimerHandle? VoxelDurationTimer;

	private TimerHandle? BoxDurationTimer;

	private const int MILLIONSECOND_PER_SECOND = 1000;

	private VoxelSpan? currentBox;

	private float currentBoxCellSize;

	private int currentBoxInterval;

	private bool currentBoxIsOverlap;

	private IList<VoxelSpan>? currentSpans;

	private float currentSpansCellSize;

	private int currentSpansInterval;

	private static AoiController? _Instance;

	public static AoiController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)29063, (Action<IMessage, CallbackStatus>)LeaveAoiNotify);
		Net.Instance.Register((ENotifyMessageId)29559, (Action<IMessage, CallbackStatus>)RemoveEntityAoiNotify);
		Net.Instance.Register((ENotifyMessageId)15587, (Action<IMessage, CallbackStatus>)PlayerAoiRangeNotify);
		Net.Instance.Register((ENotifyMessageId)23299, (Action<IMessage, CallbackStatus>)EntityAddNotify);
		Net.Instance.Register((ENotifyMessageId)26467, (Action<IMessage, CallbackStatus>)EntityRemoveNotify);
		Net.Instance.Register((ENotifyMessageId)15858, (Action<IMessage, CallbackStatus>)GmVoxelInfoNotify);
		Net.Instance.Register((ENotifyMessageId)29873, (Action<IMessage, CallbackStatus>)VoxelBoxNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29063);
		Net.Instance.UnRegister((ENotifyMessageId)29559);
		Net.Instance.UnRegister((ENotifyMessageId)15587);
		Net.Instance.UnRegister((ENotifyMessageId)23299);
		Net.Instance.UnRegister((ENotifyMessageId)26467);
		Net.Instance.UnRegister((ENotifyMessageId)15858);
		Net.Instance.UnRegister((ENotifyMessageId)29873);
		return true;
	}

	private void LeaveAoiNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (long entityId in ((LeaveAoiNotify)msg).EntityIds)
		{
			CreatureController.Instance.RemoveEntity(entityId, "LeaveAoiNotify", (ERemoveEntityType)0);
		}
	}

	private void RemoveEntityAoiNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		foreach (EntityRemoveInfo removeInfo in ((RemoveEntityAoiNotify)msg).RemoveInfos)
		{
			long entityId = removeInfo.EntityId;
			CreatureController.Instance.RemoveEntity(entityId, "RemoveEntityAoiNotify", removeInfo.Type);
		}
	}

	private void PlayerAoiRangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		PlayerAoiRangeNotify val = (PlayerAoiRangeNotify)msg;
		AoiModel.Instance.MinCoordinate = new FVector((float)val.MinX, (float)val.MinY);
		AoiModel.Instance.MaxCoordinate = new FVector((float)val.MaxX, (float)val.MaxY);
	}

	private void EntityAddNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		EntityAddNotify val = (EntityAddNotify)msg;
		Instance.AddEntityPb((IList<EntityPb>)val.EntityPbs, val.IsAdd, callbackStatus);
	}

	private void AddEntityPb(IList<EntityPb> entities, bool add, CallbackStatus callbackStatus)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Invalid comparison between Unknown and I4
		int num = 0;
		if (callbackStatus.CallbackCount == 0)
		{
			callbackStatus.IsFinished = false;
		}
		else
		{
			num = (int)callbackStatus.UserData;
		}
		if (num >= entities.Count)
		{
			callbackStatus.IsFinished = true;
			return;
		}
		EntityPb val = entities[num];
		callbackStatus.UserData = ++num;
		if (val == null)
		{
			callbackStatus.IsFinished = true;
			return;
		}
		long id = val.Id;
		CreatureController.Instance.CheckDelayRemove(id, val.ConfigType, val.ConfigId);
		CreatureController.Instance.CheckPendingRemove(id, val.ConfigType, val.ConfigId);
		if (CreatureModel.Instance.RemoveCreaturePendingSet.Contains(id))
		{
			CreatureModel.Instance.RemoveRemoveCreaturePending(id);
			return;
		}
		if (CreatureModel.Instance.RemovePreCreature(id))
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)3, "[AoiController.AddEntityPb]更新先行创建实体的信息。", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)id)));
			((Entity)CreatureModel.Instance.GetEntity(id).Entity).GetComponent<CreatureDataComponent>().SetPbDataByProtocol(val);
			return;
		}
		if ((int)val.ConfigType == 1)
		{
			ClientEntityInfo clientEntityInfo = CreatureModel.Instance.GetClientEntityInfo(val.ConfigId);
			if (clientEntityInfo != null && clientEntityInfo.IsClientEntity && !clientEntityInfo.IsServerEntity)
			{
				clientEntityInfo.UpdateFlag(EClientEntityFlag.ServerEntity);
				return;
			}
		}
		EntityHandle entityHandle = CreatureController.Instance.CreateEntity(val, "AOI");
		if (entityHandle == null || !entityHandle.Valid)
		{
			return;
		}
		if (!GameModeModel.Instance.MapDone)
		{
			GameModeModel instance = GameModeModel.Instance;
			ELoadingPhase loadingPhase = instance.LoadingPhase;
			if (instance.PreAwakeEntityDuringLoad && loadingPhase >= ELoadingPhase.CheckVoxelStreamingEnd && loadingPhase <= ELoadingPhase.CheckStreamingStart && CreatureModel.Instance.IsEntityNeedPreAwake(entityHandle))
			{
				CreatureController.Instance.LoadEntityAsync(entityHandle, null, bPreAwake: true);
			}
		}
		else
		{
			CreatureController.Instance.LoadEntityAsync(entityHandle);
		}
	}

	private void DrawDebugVoxel(VoxelSpan span, float cellSize, int interval, bool isOverlap = false)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		double num = (double)cellSize * 0.5;
		FVectorDouble val = new FVectorDouble((double)span.X + num, (double)span.Y + num, (double)(span.Smax + span.Smin) * 0.5);
		FVectorDouble val2 = new FVectorDouble(num, num, (double)(span.Smax - span.Smin) * 0.5);
		FRotator val3 = new FRotator(0f, 0f, 0f);
		FLinearColor val4 = (isOverlap ? new FLinearColor(1f, 0f, 0f, 1f) : new FLinearColor(0f, 1f, 0f, 1f));
		int num2 = 1;
		int num3 = interval / 1000;
		UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.World, val, val2, val4, val3, (float)num3, (float)num2);
	}

	public void StopDrawDebugVoxel()
	{
		if (BoxDurationTimer != null)
		{
			if (TimerSystem.Instance.Has(BoxDurationTimer))
			{
				TimerSystem.Instance.Remove(BoxDurationTimer);
			}
			BoxDurationTimer = null;
		}
		if (VoxelDurationTimer != null)
		{
			if (TimerSystem.Instance.Has(VoxelDurationTimer))
			{
				TimerSystem.Instance.Remove(VoxelDurationTimer);
			}
			VoxelDurationTimer = null;
		}
	}

	private void VoxelBoxTimerCallback(float delta)
	{
		if (currentBox != null)
		{
			DrawDebugVoxel(currentBox, currentBoxCellSize, currentBoxInterval, currentBoxIsOverlap);
		}
	}

	private void VoxelBoxNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		GmIsOverlapNotify val = (GmIsOverlapNotify)msg;
		int num = 2000;
		currentBox = val.Box;
		currentBoxCellSize = val.CellSize;
		currentBoxInterval = num;
		currentBoxIsOverlap = val.IsOverlap;
		TimerHandle val2 = TimerSystem.Instance.Forever((TTimerAction)VoxelBoxTimerCallback, (float)num, 1f, (Stat)null, (string)null, true);
		if (val2 != null)
		{
			if (BoxDurationTimer != null && TimerSystem.Instance.Has(BoxDurationTimer))
			{
				TimerSystem.Instance.Remove(BoxDurationTimer);
			}
			BoxDurationTimer = val2;
		}
	}

	private void GmVoxelTimerCallback(float delta)
	{
		if (currentSpans == null)
		{
			return;
		}
		foreach (VoxelSpan currentSpan in currentSpans)
		{
			DrawDebugVoxel(currentSpan, currentSpansCellSize, currentSpansInterval);
		}
	}

	private void GmVoxelInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		GmVoxelInfoNotify val = (GmVoxelInfoNotify)msg;
		int num = 2000;
		currentSpans = (IList<VoxelSpan>?)val.Spans;
		currentSpansCellSize = val.CellSize;
		currentSpansInterval = num;
		TimerHandle val2 = TimerSystem.Instance.Forever((TTimerAction)GmVoxelTimerCallback, (float)num, 1f, (Stat)null, (string)null, true);
		if (val2 != null)
		{
			if (VoxelDurationTimer != null && TimerSystem.Instance.Has(VoxelDurationTimer))
			{
				TimerSystem.Instance.Remove(VoxelDurationTimer);
			}
			VoxelDurationTimer = val2;
		}
	}

	public void AddMonsterSizeTag(Entity entity)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		int? num;
		if (component == null)
		{
			num = null;
		}
		else
		{
			MonsterComponent? monsterComponent = component.GetMonsterComponent();
			num = ((monsterComponent != null) ? new int?(monsterComponent.FightConfigId) : ((int?)null));
		}
		int? num2 = num;
		BaseTagComponent component2 = entity.GetComponent<BaseTagComponent>();
		if (!num2.HasValue || num2 == 0 || component2 == null || !((EntityComponent)component2).Valid)
		{
			return;
		}
		Nullable config = ConfigMonsterBattleConfById.GetConfig(num2.Value, true);
		if (!config.HasValue)
		{
			return;
		}
		MonsterBattleConf value = config.Value;
		Nullable config2 = ConfigMonsterSizeIdById.GetConfig(value.MonsterSizeId, true);
		if (!config2.HasValue)
		{
			return;
		}
		MonsterSizeId value2 = config2.Value;
		if (value2.MonsterSizeTagLength <= 0)
		{
			return;
		}
		value2 = config2.Value;
		foreach (string item in value2.MonsterSizeTagIter())
		{
			component2.AddTag(GameplayTagUtils.GetTagIdByName(item));
		}
	}

	private void EntityRemoveNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		EntityRemoveNotify val = (EntityRemoveNotify)msg;
		int callbackCount = status.CallbackCount;
		status.IsFinished = callbackCount + 1 >= val.RemoveInfos.Count;
		if (callbackCount < val.RemoveInfos.Count)
		{
			ProcessRemoveEntity(val, callbackCount);
		}
	}

	private static void ProcessRemoveEntity(EntityRemoveNotify data, int index)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		EntityRemoveInfo val = data.RemoveInfos[index];
		long entityId = val.EntityId;
		EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
		if (entity != null && entity.Valid)
		{
			CreatureDataComponent component = ((Entity)entity.Entity).GetComponent<CreatureDataComponent>();
			if (component.IsClientEntity)
			{
				ClientEntityInfo clientEntityInfo = CreatureModel.Instance.GetClientEntityInfo(component.GetPbDataId());
				if (clientEntityInfo != null)
				{
					clientEntityInfo.RemoveFlag(EClientEntityFlag.ServerEntity);
					CreatureController.Instance.TryRemoveClientEntity(component.GetPbDataId(), "[ClientEntity] EntityRemoveNotify");
					return;
				}
			}
		}
		CreatureController.Instance.RemoveEntity(entityId, "EntityRemoveNotify", val.Type);
	}

	public NetOnceBudgetClass QueryNextBudgetClass()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			OnceCallbackInfo val = default;
			if (!Net.Instance.PeekNextRunnableCallback(ref val))
			{
				return (NetOnceBudgetClass)2;
			}
			if (val.MessageId != 23299 && val.MessageId != 26467)
			{
				if (val.MessageId == 18089)
				{
					IMessage message = val.Message;
					EntityActiveResponse val2 = (EntityActiveResponse)(object)((message is EntityActiveResponse) ? message : null);
					if (val2 != null && (int)val2.ErrorCode == 0)
					{
						goto IL_0054;
					}
				}
				if (val.MessageId == 28797)
				{
					IMessage message2 = val.Message;
					ApplySceneClientEntityIncIdResponse val3 = (ApplySceneClientEntityIncIdResponse)(object)((message2 is ApplySceneClientEntityIncIdResponse) ? message2 : null);
					if (val3 != null && (int)val3.ErrorCode == 0)
					{
						return (NetOnceBudgetClass)4;
					}
				}
				return (NetOnceBudgetClass)0;
			}
			goto IL_0054;
			IL_0054:
			return (NetOnceBudgetClass)1;
		}
		catch (Exception item)
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)37, "[OnceTask]分类查询失败", new ReadOnlySpan<(string, object)>(("Exception", (object)item)));
			return (NetOnceBudgetClass)3;
		}
	}

	public static AoiController GetOrCreateInstance()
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
		_Instance = new AoiController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AoiController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
