using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IProceduralVisualBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IProceduralVisualBase_Union)typeId switch
		{
			IProceduralVisualBase_Union.IProceduralVisualBase => IProceduralVisualBaseVerify.Verify(verifier, tablePos), 
			IProceduralVisualBase_Union.IProceduralVisualLookAt => IProceduralVisualLookAtVerify.Verify(verifier, tablePos), 
			IProceduralVisualBase_Union.ISearchlightRotate => ISearchlightRotateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
