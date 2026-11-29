using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionAddPlayBubble : FlowActionBase
{
	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		AddPlayBubble val2 = (AddPlayBubble)(object)((val is AddPlayBubble) ? val : null);
		if (val2 != null && val2.EntityIds.Count != 0)
		{
			CharacterDynamicFlowData data = CreateCharacterFlowData(val2);
			DynamicFlowController.Instance.AddDynamicFlow(data);
			FinishExecute(isSuccess: true);
		}
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}

	private CharacterDynamicFlowData CreateCharacterFlowData(AddPlayBubble flowData)
	{
		return new CharacterDynamicFlowData
		{
			MasterInfo = new DynamicFlowActorInfo
			{
				PbDataId = flowData.EntityIds[0]
			},
			BubbleData = flowData,
			Type = EDynamicFlowType.FlowAction
		};
	}
}
