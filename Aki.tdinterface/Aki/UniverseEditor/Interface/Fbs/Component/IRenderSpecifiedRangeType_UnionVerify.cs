using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IRenderSpecifiedRangeType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRenderSpecifiedRangeType_Union)typeId switch
		{
			IRenderSpecifiedRangeType_Union.IRenderSpecifiedRangeType => IRenderSpecifiedRangeTypeVerify.Verify(verifier, tablePos), 
			IRenderSpecifiedRangeType_Union.IRenderFlowerBridge => IRenderFlowerBridgeVerify.Verify(verifier, tablePos), 
			IRenderSpecifiedRangeType_Union.IRenderBookPage => IRenderBookPageVerify.Verify(verifier, tablePos), 
			IRenderSpecifiedRangeType_Union.IRenderFogBarrier => IRenderFogBarrierVerify.Verify(verifier, tablePos), 
			IRenderSpecifiedRangeType_Union.IRenderQuantumFollowShooter => IRenderQuantumFollowShooterVerify.Verify(verifier, tablePos), 
			IRenderSpecifiedRangeType_Union.IRenderBeforeYourEyesSceneReveal => IRenderBeforeYourEyesSceneRevealVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
