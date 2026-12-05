using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ILevelAIBehaviourBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILevelAIBehaviourBase_Union)typeId switch
		{
			ILevelAIBehaviourBase_Union.ILevelAIBehaviourBase => ILevelAIBehaviourBaseVerify.Verify(verifier, tablePos), 
			ILevelAIBehaviourBase_Union.ILevelAIBehaviourSpline => ILevelAIBehaviourSplineVerify.Verify(verifier, tablePos), 
			ILevelAIBehaviourBase_Union.IInteractBehaviourActions => IInteractBehaviourActionsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
