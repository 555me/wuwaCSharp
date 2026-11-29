using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class TEnergyFishStateVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEnergyFishState)typeId switch
		{
			TEnergyFishState.IEnergyFishFollowState => IEnergyFishFollowStateVerify.Verify(verifier, tablePos), 
			TEnergyFishState.IEnergyFishSplineState => IEnergyFishSplineStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
