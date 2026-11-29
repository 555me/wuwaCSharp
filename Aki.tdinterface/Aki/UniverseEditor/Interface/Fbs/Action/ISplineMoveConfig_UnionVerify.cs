using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISplineMoveConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISplineMoveConfig_Union)typeId switch
		{
			ISplineMoveConfig_Union.ISplineMoveConfig => ISplineMoveConfigVerify.Verify(verifier, tablePos), 
			ISplineMoveConfig_Union.IOpenSplineMove => IOpenSplineMoveVerify.Verify(verifier, tablePos), 
			ISplineMoveConfig_Union.ICloseSplineMove => ICloseSplineMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
