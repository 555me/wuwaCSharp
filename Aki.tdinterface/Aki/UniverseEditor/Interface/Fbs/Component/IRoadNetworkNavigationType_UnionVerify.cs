using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IRoadNetworkNavigationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRoadNetworkNavigationType_Union)typeId switch
		{
			IRoadNetworkNavigationType_Union.IRoadNetworkNavigationType => IRoadNetworkNavigationTypeVerify.Verify(verifier, tablePos), 
			IRoadNetworkNavigationType_Union.ITrafficNavigationConfig => ITrafficNavigationConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
