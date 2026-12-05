using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISplineMoveTargetType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISplineMoveTargetType_Union)typeId switch
		{
			ISplineMoveTargetType_Union.ISplineMoveTargetType => ISplineMoveTargetTypeVerify.Verify(verifier, tablePos), 
			ISplineMoveTargetType_Union.IEntitySplineMoveTarget => IEntitySplineMoveTargetVerify.Verify(verifier, tablePos), 
			ISplineMoveTargetType_Union.IPlayerSplineMoveTarget => IPlayerSplineMoveTargetVerify.Verify(verifier, tablePos), 
			ISplineMoveTargetType_Union.IAssistCharacterSplineMoveTarget => IAssistCharacterSplineMoveTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
