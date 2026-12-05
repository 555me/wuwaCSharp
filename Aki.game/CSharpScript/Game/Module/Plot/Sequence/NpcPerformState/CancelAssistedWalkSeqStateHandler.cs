using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AssistedWalk;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;

namespace CSharpScript.Game.Module.Plot.Sequence.NpcPerformState;

public class CancelAssistedWalkSeqStateHandler : SeqNpcPerformStateHandler
{
	public override ENpcGroupPerformType PerformType => (ENpcGroupPerformType)7;

	public override ENpcRelationType RelationType => ENpcRelationType.CancelAssistedWalk;

	public override NpcRelation? Capture(string key)
	{
		if (AttachMoveUtils.Instance.GetRelation(key) == null)
		{
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)75, "[SeqNpcPerformState] 取消搀扶登记失败：关系表中查不到 Key", new ReadOnlySpan<(string, object)>(("Key", (object)key)));
			return null;
		}
		return new CancelAssistedWalkSeqRelation
		{
			Key = key
		};
	}

	public override void OnBattleCharacterHidden(NpcRelation relation, string reason)
	{
		CancelAssistedWalkSeqRelation cancelAssistedWalkSeqRelation = relation as CancelAssistedWalkSeqRelation;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Key", cancelAssistedWalkSeqRelation.Key);
		buffer[1] = ("Reason", reason);
		instance.Info((ELogModule)112, (ELogAuthor)75, "[SeqNpcPerformState] 实机角色隐藏后解除搀扶", (ReadOnlySpan<(string, object)>)buffer);
		AssistedWalkUtils.Instance.RequestStopAssistedWalk(cancelAssistedWalkSeqRelation.Key, reason);
	}

	public override void Restore(NpcRelation relation, string reason)
	{
		CancelAssistedWalkSeqRelation cancelAssistedWalkSeqRelation = relation as CancelAssistedWalkSeqRelation;
		if (AttachMoveUtils.Instance.GetRelation(cancelAssistedWalkSeqRelation.Key) != null)
		{
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)75, "[SeqNpcPerformState] 取消搀扶兜底补解", new ReadOnlySpan<(string, object)>(("Key", (object)cancelAssistedWalkSeqRelation.Key)));
			AssistedWalkUtils.Instance.RequestStopAssistedWalk(cancelAssistedWalkSeqRelation.Key, reason);
		}
	}
}
