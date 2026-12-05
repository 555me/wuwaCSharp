using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class IFishState_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFishState_Union)typeId switch
		{
			IFishState_Union.IFishState => IFishStateVerify.Verify(verifier, tablePos), 
			IFishState_Union.IFishIdleState => IFishIdleStateVerify.Verify(verifier, tablePos), 
			IFishState_Union.IFishFollowState => IFishFollowStateVerify.Verify(verifier, tablePos), 
			IFishState_Union.IFishSplinePatrolState => IFishSplinePatrolStateVerify.Verify(verifier, tablePos), 
			IFishState_Union.IFishDestroyState => IFishDestroyStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
