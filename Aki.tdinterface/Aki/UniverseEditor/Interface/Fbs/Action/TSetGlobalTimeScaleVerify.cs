using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSetGlobalTimeScaleVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSetGlobalTimeScale)typeId switch
		{
			TSetGlobalTimeScale.ICloseGlobalTimeScale => ICloseGlobalTimeScaleVerify.Verify(verifier, tablePos), 
			TSetGlobalTimeScale.IOpenGlobalTimeScale => IOpenGlobalTimeScaleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
