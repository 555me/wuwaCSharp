using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IBpActorFuncTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBpActorFuncTypeBase_Union)typeId switch
		{
			IBpActorFuncTypeBase_Union.IBpActorFuncTypeBase => IBpActorFuncTypeBaseVerify.Verify(verifier, tablePos), 
			IBpActorFuncTypeBase_Union.ICarPaintChangeBpActorFunc => ICarPaintChangeBpActorFuncVerify.Verify(verifier, tablePos), 
			IBpActorFuncTypeBase_Union.IBrokenBridgeEffectInMobileBpActorFunc => IBrokenBridgeEffectInMobileBpActorFuncVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
