using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.NpcSequencePerform;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AssistedWalk;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventRemoveNpcGroupPerform : LevelEventBase
{
	public LevelEventRemoveNpcGroupPerform(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		string key = ((RemoveNpcGroupPerform)((inParams is RemoveNpcGroupPerform) ? inParams : null)).Key;
		if (HoldingHandsModel.Instance?.GetRelation(key) != null)
		{
			HoldingHandsController.Instance.RequestReleaseHands(key, "关卡行为");
		}
		if (AssistedWalkUtils.Instance.GetRelation(key) != null)
		{
			AssistedWalkUtils.Instance.RequestStopAssistedWalk(key, "关卡行为");
		}
		if (NpcSequencePerformController.Instance.HasPerform(key))
		{
			NpcSequencePerformController.Instance.Remove(key, "关卡行为");
		}
		FinishExecute(value: true);
	}
}
