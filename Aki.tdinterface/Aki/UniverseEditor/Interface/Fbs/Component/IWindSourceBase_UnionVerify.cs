using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IWindSourceBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IWindSourceBase_Union)typeId switch
		{
			IWindSourceBase_Union.IWindSourceBase => IWindSourceBaseVerify.Verify(verifier, tablePos), 
			IWindSourceBase_Union.IWindDirectional => IWindDirectionalVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
