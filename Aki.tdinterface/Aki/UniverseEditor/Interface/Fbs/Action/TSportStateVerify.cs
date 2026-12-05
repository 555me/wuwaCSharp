using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSportStateVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSportState)typeId switch
		{
			TSportState.IPetalFlyConfig => IPetalFlyConfigVerify.Verify(verifier, tablePos), 
			TSportState.IPetalGrabConfig => IPetalGrabConfigVerify.Verify(verifier, tablePos), 
			TSportState.ISkiConfig => ISkiConfigVerify.Verify(verifier, tablePos), 
			TSportState.ISlideConfig => ISlideConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
