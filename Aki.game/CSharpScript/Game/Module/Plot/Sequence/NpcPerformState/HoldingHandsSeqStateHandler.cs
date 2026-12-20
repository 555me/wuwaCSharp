using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.Sequence.NpcPerformState;

public class HoldingHandsSeqStateHandler : SeqNpcPerformStateHandler
{
	public override ENpcGroupPerformType PerformType => (ENpcGroupPerformType)0;

	public override ENpcRelationType RelationType => ENpcRelationType.HoldingHands;

	public override NpcRelation? Capture(string key)
	{
		return HoldingHandsModel.Instance.GetRelation(key);
	}

	public override void Restore(NpcRelation relation, string reason)
	{
		HoldingHandsRelation holdingHandsRelation = relation as HoldingHandsRelation;
		CharacterModel instance = CharacterModel.Instance;
		CharacterHoldingHandsComponent? leader = holdingHandsRelation.Leader;
		EntityHandle handleByEntity = instance.GetHandleByEntity((leader != null) ? ((EntityComponent)leader).Entity : null);
		CharacterModel instance2 = CharacterModel.Instance;
		CharacterHoldingHandsComponent? follower = holdingHandsRelation.Follower;
		EntityHandle handleByEntity2 = instance2.GetHandleByEntity((follower != null) ? ((EntityComponent)follower).Entity : null);
		if (handleByEntity == null || handleByEntity2 == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("leaderHandle", handleByEntity);
			buffer[1] = ("followerHandle", handleByEntity2);
			instance3.Error((ELogModule)115, (ELogAuthor)75, "[SeqNpcPerformState] 牵手者获取失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			HoldingHandsController.Instance.RequestHoldHands(holdingHandsRelation.Key, handleByEntity, handleByEntity2, holdingHandsRelation.LeaderHandType, false, waitServer: false, reason);
		}
	}
}
