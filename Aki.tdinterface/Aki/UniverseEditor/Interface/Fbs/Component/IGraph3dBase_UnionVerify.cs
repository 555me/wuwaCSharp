using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IGraph3dBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGraph3dBase_Union)typeId switch
		{
			IGraph3dBase_Union.IGraph3dBase => IGraph3dBaseVerify.Verify(verifier, tablePos), 
			IGraph3dBase_Union.IGraph3dNormal => IGraph3dNormalVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
