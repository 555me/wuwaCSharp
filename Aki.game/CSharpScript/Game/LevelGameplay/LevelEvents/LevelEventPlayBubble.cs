using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventPlayBubble : LevelEventBase
{
	public LevelEventPlayBubble(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		PlayBubble val = (PlayBubble)(object)((inParams is PlayBubble) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		CharacterDynamicFlowData characterDynamicFlowData = null;
		int? entityId = val.EntityId;
		if (entityId.HasValue && entityId.GetValueOrDefault() != 0)
		{
			if (context is GeneralLogicTreeContext generalLogicTreeContext)
			{
				GeneralLogicTreeModel.Instance.GetBehaviorTree(generalLogicTreeContext.TreeIncId)?.AddDynamicFlowNpc(val.EntityId.Value);
			}
			characterDynamicFlowData = CreateCharacterFlowDataFromPbDataId(val.EntityId.Value, val);
		}
		else
		{
			int num = 0;
			if (context is EntityContext entityContext)
			{
				num = entityContext.EntityId.GetValueOrDefault();
			}
			else if (context is TriggerContext triggerContext)
			{
				num = triggerContext.TriggerEntityId.GetValueOrDefault();
			}
			Entity val2 = EntitySystem.Instance.Get(num);
			long? num2 = ((val2 != null) ? val2.GetComponent<BaseActorComponent>() : null)?.CreatureData.GetCreatureDataId();
			if (num2.HasValue)
			{
				characterDynamicFlowData = CreateCharacterFlowDataFromCreatureId(num2.Value, val);
			}
		}
		if (characterDynamicFlowData == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("EntityId", val.EntityId);
			buffer[1] = ("FlowId", ((IFlowIndex)val.Flow).FlowId);
			buffer[2] = ("FlowName", ((IFlowIndex)val.Flow).FlowListName);
			buffer[3] = ("State", val.Flow.StateId);
			buffer[4] = ("ContextType", context.Type);
			instance.Error((ELogModule)119, (ELogAuthor)51, "添加动态冒泡失败,无法创建动态冒泡数据", (ReadOnlySpan<(string, object)>)buffer);
			FinishExecute(value: false);
		}
		else
		{
			DynamicFlowController.Instance.AddDynamicFlow(characterDynamicFlowData);
			FinishExecute(value: true);
		}
	}

	private CharacterDynamicFlowData CreateCharacterFlowDataFromPbDataId(int pbDataId, PlayBubble param)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		CharacterDynamicFlowData characterDynamicFlowData = new CharacterDynamicFlowData();
		AddPlayBubble val = new AddPlayBubble();
		int num = 1;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = pbDataId;
		val.EntityIds = list;
		val.Flow = param.Flow;
		val.WaitTime = 0;
		val.IsRangeFollowEntity = param.IsRangeFollowEntity;
		val.IsAudioOccludedByScene = param.IsAudioOccludedByScene;
		AddPlayBubble bubbleData = val;
		DynamicFlowActorInfo masterInfo = new DynamicFlowActorInfo();
		masterInfo.PbDataId = pbDataId;
		characterDynamicFlowData.MasterInfo = masterInfo;
		characterDynamicFlowData.BubbleData = bubbleData;
		characterDynamicFlowData.Type = EDynamicFlowType.LevelEventClient;
		characterDynamicFlowData.Callback = () =>
		{
			DynamicFlowController.Instance.RemoveDynamicFlow(masterInfo);
		};
		return characterDynamicFlowData;
	}

	private CharacterDynamicFlowData CreateCharacterFlowDataFromCreatureId(long creatureId, PlayBubble param)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		CharacterDynamicFlowData characterDynamicFlowData = new CharacterDynamicFlowData();
		AddPlayBubble bubbleData = new AddPlayBubble
		{
			EntityIds = new List<int>(),
			Flow = param.Flow,
			WaitTime = 0,
			IsRangeFollowEntity = param.IsRangeFollowEntity,
			IsAudioOccludedByScene = param.IsAudioOccludedByScene
		};
		DynamicFlowActorInfo masterInfo = new DynamicFlowActorInfo();
		masterInfo.CreatureId = creatureId;
		characterDynamicFlowData.MasterInfo = masterInfo;
		characterDynamicFlowData.BubbleData = bubbleData;
		characterDynamicFlowData.Type = EDynamicFlowType.LevelEventClient;
		characterDynamicFlowData.Callback = () =>
		{
			DynamicFlowController.Instance.RemoveDynamicFlow(masterInfo);
		};
		return characterDynamicFlowData;
	}
}
