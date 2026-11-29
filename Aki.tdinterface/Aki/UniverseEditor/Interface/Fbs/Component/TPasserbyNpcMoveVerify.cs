using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TPasserbyNpcMoveVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPasserbyNpcMove)typeId switch
		{
			TPasserbyNpcMove.IPasserbyNpcLiftMove => IPasserbyNpcLiftMoveVerify.Verify(verifier, tablePos), 
			TPasserbyNpcMove.IPasserbyNpcSplineMove => IPasserbyNpcSplineMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
