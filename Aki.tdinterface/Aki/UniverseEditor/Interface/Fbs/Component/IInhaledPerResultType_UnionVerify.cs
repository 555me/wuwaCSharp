using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IInhaledPerResultType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInhaledPerResultType_Union)typeId switch
		{
			IInhaledPerResultType_Union.IInhaledPerResultType => IInhaledPerResultTypeVerify.Verify(verifier, tablePos), 
			IInhaledPerResultType_Union.IInhaledDestroySelf => IInhaledDestroySelfVerify.Verify(verifier, tablePos), 
			IInhaledPerResultType_Union.IInhaledChangeSelfState => IInhaledChangeSelfStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
