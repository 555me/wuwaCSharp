using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPresentationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPresentationType_Union)typeId switch
		{
			IPresentationType_Union.IPresentationType => IPresentationTypeVerify.Verify(verifier, tablePos), 
			IPresentationType_Union.IResetPresentationFailure => IResetPresentationFailureVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
