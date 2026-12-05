using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class TFishStateVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFishState)typeId switch
		{
			TFishState.IFishDestroyState => IFishDestroyStateVerify.Verify(verifier, tablePos), 
			TFishState.IFishFollowState => IFishFollowStateVerify.Verify(verifier, tablePos), 
			TFishState.IFishIdleState => IFishIdleStateVerify.Verify(verifier, tablePos), 
			TFishState.IFishSplinePatrolState => IFishSplinePatrolStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
