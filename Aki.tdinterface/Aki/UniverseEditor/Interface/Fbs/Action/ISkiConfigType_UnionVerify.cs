using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISkiConfigType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISkiConfigType_Union)typeId switch
		{
			ISkiConfigType_Union.ISkiConfigType => ISkiConfigTypeVerify.Verify(verifier, tablePos), 
			ISkiConfigType_Union.IOpenSkiConfig => IOpenSkiConfigVerify.Verify(verifier, tablePos), 
			ISkiConfigType_Union.ICloseSkiConfig => ICloseSkiConfigVerify.Verify(verifier, tablePos), 
			ISkiConfigType_Union.IAccelerateSkiConfig => IAccelerateSkiConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
