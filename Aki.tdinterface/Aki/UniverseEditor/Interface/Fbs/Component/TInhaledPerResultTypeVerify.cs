using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TInhaledPerResultTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TInhaledPerResultType)typeId switch
		{
			TInhaledPerResultType.IInhaledChangeSelfState => IInhaledChangeSelfStateVerify.Verify(verifier, tablePos), 
			TInhaledPerResultType.IInhaledDestroySelf => IInhaledDestroySelfVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
