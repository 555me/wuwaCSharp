using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TBpActorFuncTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TBpActorFuncType)typeId switch
		{
			TBpActorFuncType.IBrokenBridgeEffectInMobileBpActorFunc => IBrokenBridgeEffectInMobileBpActorFuncVerify.Verify(verifier, tablePos), 
			TBpActorFuncType.ICarPaintChangeBpActorFunc => ICarPaintChangeBpActorFuncVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
