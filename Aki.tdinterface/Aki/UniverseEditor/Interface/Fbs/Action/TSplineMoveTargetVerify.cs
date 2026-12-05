using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSplineMoveTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSplineMoveTarget)typeId switch
		{
			TSplineMoveTarget.IAssistCharacterSplineMoveTarget => IAssistCharacterSplineMoveTargetVerify.Verify(verifier, tablePos), 
			TSplineMoveTarget.IEntitySplineMoveTarget => IEntitySplineMoveTargetVerify.Verify(verifier, tablePos), 
			TSplineMoveTarget.IPlayerSplineMoveTarget => IPlayerSplineMoveTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
