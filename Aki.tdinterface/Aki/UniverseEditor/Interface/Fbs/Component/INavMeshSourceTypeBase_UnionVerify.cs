using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class INavMeshSourceTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INavMeshSourceTypeBase_Union)typeId switch
		{
			INavMeshSourceTypeBase_Union.INavMeshSourceTypeBase => INavMeshSourceTypeBaseVerify.Verify(verifier, tablePos), 
			INavMeshSourceTypeBase_Union.INavMeshAkiEntitySource => INavMeshAkiEntitySourceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
