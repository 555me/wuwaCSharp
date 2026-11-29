using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPathLineFacingType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPathLineFacingType_Union)typeId switch
		{
			IPathLineFacingType_Union.IPathLineFacingType => IPathLineFacingTypeVerify.Verify(verifier, tablePos), 
			IPathLineFacingType_Union.IPathLineFacingCurrentDirection => IPathLineFacingCurrentDirectionVerify.Verify(verifier, tablePos), 
			IPathLineFacingType_Union.IPathLineFacingCustomDirection => IPathLineFacingCustomDirectionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
