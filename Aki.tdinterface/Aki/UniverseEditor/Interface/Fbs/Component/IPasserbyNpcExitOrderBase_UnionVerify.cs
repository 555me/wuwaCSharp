using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPasserbyNpcExitOrderBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPasserbyNpcExitOrderBase_Union)typeId switch
		{
			IPasserbyNpcExitOrderBase_Union.IPasserbyNpcExitOrderBase => IPasserbyNpcExitOrderBaseVerify.Verify(verifier, tablePos), 
			IPasserbyNpcExitOrderBase_Union.IPasserbyNpcNearSplineStartFirstExitOrder => IPasserbyNpcNearSplineStartFirstExitOrderVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
