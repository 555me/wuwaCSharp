using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPasserbyNpcMoveBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPasserbyNpcMoveBase_Union)typeId switch
		{
			IPasserbyNpcMoveBase_Union.IPasserbyNpcMoveBase => IPasserbyNpcMoveBaseVerify.Verify(verifier, tablePos), 
			IPasserbyNpcMoveBase_Union.IPasserbyNpcSplineMove => IPasserbyNpcSplineMoveVerify.Verify(verifier, tablePos), 
			IPasserbyNpcMoveBase_Union.IPasserbyNpcLiftMove => IPasserbyNpcLiftMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
