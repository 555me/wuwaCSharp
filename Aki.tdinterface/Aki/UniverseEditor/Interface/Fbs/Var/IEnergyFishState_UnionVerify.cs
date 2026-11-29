using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class IEnergyFishState_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEnergyFishState_Union)typeId switch
		{
			IEnergyFishState_Union.IEnergyFishState => IEnergyFishStateVerify.Verify(verifier, tablePos), 
			IEnergyFishState_Union.IEnergyFishSplineState => IEnergyFishSplineStateVerify.Verify(verifier, tablePos), 
			IEnergyFishState_Union.IEnergyFishFollowState => IEnergyFishFollowStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
