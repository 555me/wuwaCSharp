using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPasserbyNpcLiftMoveBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPasserbyNpcLiftMoveBase_Union)typeId switch
		{
			IPasserbyNpcLiftMoveBase_Union.IPasserbyNpcLiftMoveBase => IPasserbyNpcLiftMoveBaseVerify.Verify(verifier, tablePos), 
			IPasserbyNpcLiftMoveBase_Union.IPasserbyNpcRideLiftLeaveOnArrivalMove => IPasserbyNpcRideLiftLeaveOnArrivalMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
