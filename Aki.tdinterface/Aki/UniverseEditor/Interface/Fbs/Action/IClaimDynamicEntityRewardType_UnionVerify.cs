using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IClaimDynamicEntityRewardType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IClaimDynamicEntityRewardType_Union)typeId switch
		{
			IClaimDynamicEntityRewardType_Union.IClaimDynamicEntityRewardType => IClaimDynamicEntityRewardTypeVerify.Verify(verifier, tablePos), 
			IClaimDynamicEntityRewardType_Union.IClaimDynamicTrafficReward => IClaimDynamicTrafficRewardVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
