using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TFanInteractOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFanInteractOption)typeId switch
		{
			TFanInteractOption.IFanInteractByFKey => IFanInteractByFKeyVerify.Verify(verifier, tablePos), 
			TFanInteractOption.IFanInteractByHit => IFanInteractByHitVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
