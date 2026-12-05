using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISpawnConfigType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISpawnConfigType_Union)typeId switch
		{
			ISpawnConfigType_Union.ISpawnConfigType => ISpawnConfigTypeVerify.Verify(verifier, tablePos), 
			ISpawnConfigType_Union.ITemplateMatrix => ITemplateMatrixVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
