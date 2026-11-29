using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class ILevelPlayReward_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILevelPlayReward_Union)typeId switch
		{
			ILevelPlayReward_Union.ILevelPlayReward => ILevelPlayRewardVerify.Verify(verifier, tablePos), 
			ILevelPlayReward_Union.INoneRewardParam => INoneRewardParamVerify.Verify(verifier, tablePos), 
			ILevelPlayReward_Union.IAutomaticRewardParam => IAutomaticRewardParamVerify.Verify(verifier, tablePos), 
			ILevelPlayReward_Union.IVariableRewardParam => IVariableRewardParamVerify.Verify(verifier, tablePos), 
			ILevelPlayReward_Union.IInteractRewardParam => IInteractRewardParamVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
