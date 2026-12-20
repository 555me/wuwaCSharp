using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Google.Protobuf;

[Controller(0)]
public class DynamicFlowController : ControllerBase
{
	public const float DEFAULT_BUBBLE_ENTER_RANGE = 500f;

	public const float DEFAULT_BUBBLE_LEAVE_RANGE = 1500f;

	public const float DEFAULT_BUBBLE_LEAVE_HEIGHT = 3000f;

	private readonly Dictionary<int, CharacterDynamicFlowData> PbDataIdFlowDataMap = new Dictionary<int, CharacterDynamicFlowData>();

	private readonly Dictionary<long, CharacterDynamicFlowData> CreatureIdFlowDataMap = new Dictionary<long, CharacterDynamicFlowData>();

	private readonly Dictionary<int, DynamicFlowActorInfo> PbDataIdFlowActors = new Dictionary<int, DynamicFlowActorInfo>();

	private readonly Dictionary<long, DynamicFlowActorInfo> CreatureIdFlowActors = new Dictionary<long, DynamicFlowActorInfo>();

	private readonly Dictionary<EDynamicFlowType, int> DynamicFlowTypePriority = new Dictionary<EDynamicFlowType, int>();

	private const int DEFAULT_TYPE_PRIORITY = 1;

	private static DynamicFlowController? _Instance;

	public static DynamicFlowController Instance => _Instance;

	protected override bool OnInit()
	{
		SetUpDynamicFlowTypePriority();
		Net.Instance.Register((ENotifyMessageId)29114, (Action<IMessage, CallbackStatus>)AddDynamicFlowNotify);
		Net.Instance.Register((ENotifyMessageId)24398, (Action<IMessage, CallbackStatus>)ClearDynamicFlowNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29114);
		Net.Instance.UnRegister((ENotifyMessageId)24398);
		return true;
	}

	private void SetUpDynamicFlowTypePriority()
	{
		DynamicFlowTypePriority[EDynamicFlowType.LevelAi] = 5;
		DynamicFlowTypePriority[EDynamicFlowType.LevelEventClient] = 20;
		DynamicFlowTypePriority[EDynamicFlowType.LevelEventServer] = 20;
		DynamicFlowTypePriority[EDynamicFlowType.FlowAction] = 20;
	}

	private void AddDynamicFlowNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		EntityAddBubbleNotify val = (EntityAddBubbleNotify)msg;
		AddPlayBubble bubbleData = BubbleConfig.Instance.GetBubbleData(val.ActionGuid);
		long creatureId = MathUtils.Instance.LongToNumber(val.EntityId);
		if (bubbleData != null)
		{
			CharacterDynamicFlowData data = ((bubbleData.EntityIds.Count != 0) ? CreateCharacterFlowData(bubbleData) : CreateCharacterFlowDataForMasterCreatureId(creatureId, bubbleData));
			AddDynamicFlow(data);
		}
	}

	private void ClearDynamicFlowNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		EntityRemoveBubbleNotify val = (EntityRemoveBubbleNotify)msg;
		AddPlayBubble bubbleData = BubbleConfig.Instance.GetBubbleData(val.ActionGuid);
		long creatureId = MathUtils.Instance.LongToNumber(val.EntityId);
		if (bubbleData != null)
		{
			DynamicFlowActorInfo dynamicFlowActorInfo = new DynamicFlowActorInfo();
			if (bubbleData.EntityIds.Count != 0)
			{
				dynamicFlowActorInfo.PbDataId = bubbleData.EntityIds[0];
			}
			else
			{
				dynamicFlowActorInfo.CreatureId = creatureId;
			}
			RemoveDynamicFlow(dynamicFlowActorInfo);
		}
	}

	public CharacterDynamicFlowData CreateCharacterFlowData(AddPlayBubble flowData)
	{
		return new CharacterDynamicFlowData
		{
			MasterInfo = new DynamicFlowActorInfo
			{
				PbDataId = ((flowData.EntityIds.Count != 0) ? flowData.EntityIds[0] : 0)
			},
			BubbleData = flowData,
			Type = EDynamicFlowType.LevelEventServer
		};
	}

	public CharacterDynamicFlowData CreateCharacterFlowDataForMasterCreatureId(long creatureId, AddPlayBubble flowData)
	{
		return new CharacterDynamicFlowData
		{
			MasterInfo = new DynamicFlowActorInfo
			{
				CreatureId = creatureId
			},
			BubbleData = flowData,
			Type = EDynamicFlowType.LevelEventServer
		};
	}

	public bool AddDynamicFlow(CharacterDynamicFlowData data)
	{
		if (data?.BubbleData == null)
		{
			return false;
		}
		int dynamicFlowPriority = GetDynamicFlowPriority(data.Type);
		foreach (int entityId in data.BubbleData.EntityIds)
		{
			if (PbDataIdFlowActors.ContainsKey(entityId))
			{
				CharacterDynamicFlowData dynamicFlowByActorPbDataId = GetDynamicFlowByActorPbDataId(entityId);
				int dynamicFlowPriority2 = GetDynamicFlowPriority(dynamicFlowByActorPbDataId.Type);
				if (dynamicFlowPriority <= dynamicFlowPriority2)
				{
					return false;
				}
			}
		}
		DynamicFlowActorInfo? masterInfo = data.MasterInfo;
		if (masterInfo == null || !masterInfo.IsValid())
		{
			return false;
		}
		EntityHandle flowActorEntityHandle = GetFlowActorEntityHandle(data.MasterInfo);
		if (flowActorEntityHandle != null)
		{
			WorldEntity? entity = flowActorEntityHandle.Entity;
			if (((entity != null) ? new bool?(((Entity)entity).IsInit) : ((bool?)null)) == true)
			{
				WorldEntity? entity2 = flowActorEntityHandle.Entity;
				((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterFlowComponent>() : null)?.PlayDynamicFlowBegin(data);
			}
		}
		UpdateDynamicFlowCache(data, isAdd: true);
		return true;
	}

	public bool PlayInsertBubble(int pbDataId, string? textKey)
	{
		if (pbDataId == 0 || string.IsNullOrEmpty(textKey))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", pbDataId);
			buffer[1] = ("TextKey", textKey);
			instance.Warn((ELogModule)189, (ELogAuthor)27, "[插播冒泡] 参数无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(pbDataId);
		if (entityByPbDataId == null || !entityByPbDataId.IsInit)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", pbDataId);
			buffer2[1] = ("TextKey", textKey);
			instance2.Info((ELogModule)189, (ELogAuthor)27, "[插播冒泡] 实体未创建或未初始化，丢弃", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		WorldEntity? entity = entityByPbDataId.Entity;
		CharacterFlowComponent characterFlowComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterFlowComponent>() : null);
		if (characterFlowComponent == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("PbDataId", pbDataId);
			buffer3[1] = ("TextKey", textKey);
			instance3.Warn((ELogModule)189, (ELogAuthor)27, "[插播冒泡] 实体没有冒泡演出组件，丢弃", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		return characterFlowComponent.PlayInsertBubble(textKey);
	}

	public bool RemoveDynamicFlow(DynamicFlowActorInfo actorInfo)
	{
		DynamicFlowActorInfo masterActorInfoByActorInfo = GetMasterActorInfoByActorInfo(actorInfo);
		if (masterActorInfoByActorInfo == null)
		{
			return false;
		}
		CharacterDynamicFlowData dynamicFlowByMasterActorInfo = GetDynamicFlowByMasterActorInfo(masterActorInfoByActorInfo);
		if (dynamicFlowByMasterActorInfo == null)
		{
			return false;
		}
		EntityHandle flowActorEntityHandle = GetFlowActorEntityHandle(masterActorInfoByActorInfo);
		if (flowActorEntityHandle != null)
		{
			WorldEntity? entity = flowActorEntityHandle.Entity;
			if (((entity != null) ? new bool?(((Entity)entity).IsInit) : ((bool?)null)) == true)
			{
				WorldEntity? entity2 = flowActorEntityHandle.Entity;
				((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterFlowComponent>() : null)?.PlayDynamicFlowEnd();
			}
		}
		UpdateDynamicFlowCache(dynamicFlowByMasterActorInfo, isAdd: false);
		return true;
	}

	protected void UpdateDynamicFlowCache(CharacterDynamicFlowData data, bool isAdd)
	{
		DynamicFlowActorInfo masterInfo = data.MasterInfo;
		if (isAdd)
		{
			if (masterInfo.PbDataId != 0)
			{
				PbDataIdFlowDataMap[masterInfo.PbDataId] = data;
				PbDataIdFlowActors[masterInfo.PbDataId] = masterInfo;
			}
			if (masterInfo.CreatureId != 0L)
			{
				CreatureIdFlowDataMap[masterInfo.CreatureId] = data;
				CreatureIdFlowActors[masterInfo.CreatureId] = masterInfo;
			}
			{
				foreach (int entityId in data.BubbleData.EntityIds)
				{
					PbDataIdFlowActors[entityId] = masterInfo;
				}
				return;
			}
		}
		foreach (int entityId2 in data.BubbleData.EntityIds)
		{
			PbDataIdFlowActors.Remove(entityId2);
		}
		PbDataIdFlowDataMap.Remove(masterInfo.PbDataId);
		PbDataIdFlowActors.Remove(masterInfo.PbDataId);
		CreatureIdFlowDataMap.Remove(masterInfo.CreatureId);
		CreatureIdFlowActors.Remove(masterInfo.CreatureId);
	}

	public EntityHandle? GetFlowActorEntityHandle(DynamicFlowActorInfo? actorInfo)
	{
		if (actorInfo == null)
		{
			return null;
		}
		EntityHandle entityHandle = null;
		if (entityHandle == null && actorInfo.PbDataId != 0)
		{
			entityHandle = CreatureModel.Instance.GetEntityByPbDataId(actorInfo.PbDataId);
		}
		if (entityHandle == null && actorInfo.CreatureId != 0L)
		{
			entityHandle = CreatureModel.Instance.GetEntity(actorInfo.CreatureId);
		}
		return entityHandle;
	}

	public CharacterDynamicFlowData? GetDynamicFlowByActorPbDataId(int pbDataId)
	{
		DynamicFlowActorInfo valueOrDefault = PbDataIdFlowActors.GetValueOrDefault(pbDataId);
		if (valueOrDefault == null)
		{
			return null;
		}
		return GetDynamicFlowByMasterActorInfo(valueOrDefault);
	}

	public CharacterDynamicFlowData? GetDynamicFlowByMasterActorPbDataId(int masterPbDataId)
	{
		if (masterPbDataId == 0)
		{
			return null;
		}
		return PbDataIdFlowDataMap.GetValueOrDefault(masterPbDataId);
	}

	public DynamicFlowActorInfo? GetMasterActorInfoByActorInfo(DynamicFlowActorInfo actorInfo)
	{
		if (actorInfo == null || !actorInfo.IsValid())
		{
			return null;
		}
		if (actorInfo.PbDataId != 0 && PbDataIdFlowActors.ContainsKey(actorInfo.PbDataId))
		{
			return PbDataIdFlowActors.GetValueOrDefault(actorInfo.PbDataId);
		}
		if (actorInfo.CreatureId != 0L && CreatureIdFlowActors.ContainsKey(actorInfo.CreatureId))
		{
			return CreatureIdFlowActors.GetValueOrDefault(actorInfo.CreatureId);
		}
		return null;
	}

	public CharacterDynamicFlowData? GetDynamicFlowByActorInfo(DynamicFlowActorInfo actorInfo)
	{
		DynamicFlowActorInfo masterActorInfoByActorInfo = GetMasterActorInfoByActorInfo(actorInfo);
		if (masterActorInfoByActorInfo == null || !masterActorInfoByActorInfo.IsValid())
		{
			return null;
		}
		return GetDynamicFlowByMasterActorInfo(masterActorInfoByActorInfo);
	}

	public CharacterDynamicFlowData? GetDynamicFlowByMasterActorInfo(DynamicFlowActorInfo masterInfo)
	{
		if (!masterInfo.IsValid())
		{
			return null;
		}
		if (masterInfo.PbDataId != 0 && PbDataIdFlowDataMap.ContainsKey(masterInfo.PbDataId))
		{
			return PbDataIdFlowDataMap.GetValueOrDefault(masterInfo.PbDataId);
		}
		if (masterInfo.CreatureId != 0L && CreatureIdFlowDataMap.ContainsKey(masterInfo.CreatureId))
		{
			return CreatureIdFlowDataMap.GetValueOrDefault(masterInfo.CreatureId);
		}
		return null;
	}

	public int GetDynamicFlowPriority(EDynamicFlowType? type)
	{
		if (!type.HasValue || !DynamicFlowTypePriority.ContainsKey(type.Value))
		{
			return 1;
		}
		return DynamicFlowTypePriority[type.Value];
	}

	public FlowRangeInfo GetRangeInfoFromConfig(float minRadius, float maxRadius, IBubbleRangeCylinderConfig? config)
	{
		FlowRangeInfo flowRangeInfo = new FlowRangeInfo();
		flowRangeInfo.MinRadius = minRadius;
		flowRangeInfo.MaxRadius = maxRadius;
		flowRangeInfo.MinHeight = 0f;
		flowRangeInfo.MaxHeight = 0f;
		if (config != null)
		{
			flowRangeInfo.MinRadius = config.InnerConfig.Radius;
			flowRangeInfo.MaxRadius = config.OuterConfig.Radius;
			flowRangeInfo.MinHeight = config.InnerConfig.Height;
			flowRangeInfo.MaxHeight = config.OuterConfig.Height;
		}
		return flowRangeInfo;
	}

	public static DynamicFlowController GetOrCreateInstance()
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
		_Instance = new DynamicFlowController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DynamicFlowController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
