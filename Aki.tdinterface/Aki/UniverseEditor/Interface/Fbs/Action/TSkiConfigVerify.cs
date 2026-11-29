using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSkiConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSkiConfig)typeId switch
		{
			TSkiConfig.IAccelerateSkiConfig => IAccelerateSkiConfigVerify.Verify(verifier, tablePos), 
			TSkiConfig.ICloseSkiConfig => ICloseSkiConfigVerify.Verify(verifier, tablePos), 
			TSkiConfig.IOpenSkiConfig => IOpenSkiConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
