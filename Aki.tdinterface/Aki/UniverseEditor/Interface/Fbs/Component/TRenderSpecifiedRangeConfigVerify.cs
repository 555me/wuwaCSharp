using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TRenderSpecifiedRangeConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRenderSpecifiedRangeConfig)typeId switch
		{
			TRenderSpecifiedRangeConfig.IRenderBeforeYourEyesSceneReveal => IRenderBeforeYourEyesSceneRevealVerify.Verify(verifier, tablePos), 
			TRenderSpecifiedRangeConfig.IRenderBookPage => IRenderBookPageVerify.Verify(verifier, tablePos), 
			TRenderSpecifiedRangeConfig.IRenderFlowerBridge => IRenderFlowerBridgeVerify.Verify(verifier, tablePos), 
			TRenderSpecifiedRangeConfig.IRenderFogBarrier => IRenderFogBarrierVerify.Verify(verifier, tablePos), 
			TRenderSpecifiedRangeConfig.IRenderQuantumFollowShooter => IRenderQuantumFollowShooterVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
