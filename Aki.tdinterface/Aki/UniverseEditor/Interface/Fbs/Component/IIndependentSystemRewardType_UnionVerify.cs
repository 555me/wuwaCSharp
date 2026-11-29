using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IIndependentSystemRewardType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IIndependentSystemRewardType_Union)typeId switch
		{
			IIndependentSystemRewardType_Union.IIndependentSystemRewardType => IIndependentSystemRewardTypeVerify.Verify(verifier, tablePos), 
			IIndependentSystemRewardType_Union.IDarkTideIndependentSystemReward => IDarkTideIndependentSystemRewardVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
