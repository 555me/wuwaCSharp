using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

public class LevelAiTaskPlayBubble : LevelAiTask
{
	protected override ELevelAiNodeResult ExecuteTask()
	{
		ActionParams? val = Params;
		PlayBubble val2 = (PlayBubble)(object)((val is PlayBubble) ? val : null);
		if (val2 == null)
		{
			return ELevelAiNodeResult.Failed;
		}
		CharacterDynamicFlowData characterDynamicFlowData = null;
		if (val2.EntityId.HasValue)
		{
			characterDynamicFlowData = CreateCharacterFlowDataFromPbDataId(val2.EntityId.Value, val2);
		}
		else
		{
			long? num = ((EntityComponent)CharacterPlanComponent).Entity.GetComponent<BaseActorComponent>()?.CreatureData.GetCreatureDataId();
			if (num.HasValue)
			{
				characterDynamicFlowData = CreateCharacterFlowDataFromCreatureId(num.Value, val2);
			}
		}
		if (characterDynamicFlowData == null)
		{
			return ELevelAiNodeResult.Failed;
		}
		DynamicFlowController.Instance.AddDynamicFlow(characterDynamicFlowData);
		return ELevelAiNodeResult.Succeeded;
	}

	private CharacterDynamicFlowData CreateCharacterFlowDataFromPbDataId(int pbDataId, PlayBubble @params)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		CharacterDynamicFlowData characterDynamicFlowData = new CharacterDynamicFlowData();
		AddPlayBubble bubbleData = new AddPlayBubble
		{
			EntityIds = new List<int> { pbDataId },
			Flow = @params.Flow,
			WaitTime = 0,
			RedDot = false,
			IsRangeFollowEntity = @params.IsRangeFollowEntity,
			IsAudioOccludedByScene = @params.IsAudioOccludedByScene
		};
		DynamicFlowActorInfo masterInfo = new DynamicFlowActorInfo();
		masterInfo.PbDataId = pbDataId;
		characterDynamicFlowData.MasterInfo = masterInfo;
		characterDynamicFlowData.BubbleData = bubbleData;
		characterDynamicFlowData.Type = EDynamicFlowType.LevelAi;
		characterDynamicFlowData.Callback = () =>
		{
			DynamicFlowController.Instance.RemoveDynamicFlow(masterInfo);
		};
		return characterDynamicFlowData;
	}

	private CharacterDynamicFlowData CreateCharacterFlowDataFromCreatureId(long creatureId, PlayBubble @params)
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
			Flow = @params.Flow,
			WaitTime = 0,
			IsRangeFollowEntity = @params.IsRangeFollowEntity,
			IsAudioOccludedByScene = @params.IsAudioOccludedByScene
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
