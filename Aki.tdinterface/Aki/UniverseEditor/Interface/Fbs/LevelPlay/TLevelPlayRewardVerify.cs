using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TLevelPlayRewardVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLevelPlayReward)typeId switch
		{
			TLevelPlayReward.IAutomaticRewardParam => IAutomaticRewardParamVerify.Verify(verifier, tablePos), 
			TLevelPlayReward.IInteractRewardParam => IInteractRewardParamVerify.Verify(verifier, tablePos), 
			TLevelPlayReward.INoneRewardParam => INoneRewardParamVerify.Verify(verifier, tablePos), 
			TLevelPlayReward.IVariableRewardParam => IVariableRewardParamVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
