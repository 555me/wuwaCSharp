using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TProceduralVisualVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TProceduralVisual)typeId switch
		{
			TProceduralVisual.IProceduralVisualLookAt => IProceduralVisualLookAtVerify.Verify(verifier, tablePos), 
			TProceduralVisual.ISearchlightRotate => ISearchlightRotateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
