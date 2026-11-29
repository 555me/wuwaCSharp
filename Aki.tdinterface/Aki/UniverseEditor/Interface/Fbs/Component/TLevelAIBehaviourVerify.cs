using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TLevelAIBehaviourVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLevelAIBehaviour)typeId switch
		{
			TLevelAIBehaviour.IInteractBehaviourActions => IInteractBehaviourActionsVerify.Verify(verifier, tablePos), 
			TLevelAIBehaviour.ILevelAIBehaviourSpline => ILevelAIBehaviourSplineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
