using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPasserbyNpcSource_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPasserbyNpcSource_Union)typeId switch
		{
			IPasserbyNpcSource_Union.IPasserbyNpcSource => IPasserbyNpcSourceVerify.Verify(verifier, tablePos), 
			IPasserbyNpcSource_Union.IPasserbyNpcTemplateSource => IPasserbyNpcTemplateSourceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
