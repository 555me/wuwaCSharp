using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPasserbyNpcGenerateTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPasserbyNpcGenerateTypeBase_Union)typeId switch
		{
			IPasserbyNpcGenerateTypeBase_Union.IPasserbyNpcGenerateTypeBase => IPasserbyNpcGenerateTypeBaseVerify.Verify(verifier, tablePos), 
			IPasserbyNpcGenerateTypeBase_Union.IPasserbyNpcRandomStandGenerate => IPasserbyNpcRandomStandGenerateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
