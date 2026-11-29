using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetGlobalTimeScaleType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetGlobalTimeScaleType_Union)typeId switch
		{
			ISetGlobalTimeScaleType_Union.ISetGlobalTimeScaleType => ISetGlobalTimeScaleTypeVerify.Verify(verifier, tablePos), 
			ISetGlobalTimeScaleType_Union.IOpenGlobalTimeScale => IOpenGlobalTimeScaleVerify.Verify(verifier, tablePos), 
			ISetGlobalTimeScaleType_Union.ICloseGlobalTimeScale => ICloseGlobalTimeScaleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
