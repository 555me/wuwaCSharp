using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TElementalBoxStateTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TElementalBoxStateTarget)typeId switch
		{
			TElementalBoxStateTarget.IElementalBoxStateFoundationSelfTarget => IElementalBoxStateFoundationSelfTargetVerify.Verify(verifier, tablePos), 
			TElementalBoxStateTarget.IElementalBoxStateFoundationTarget => IElementalBoxStateFoundationTargetVerify.Verify(verifier, tablePos), 
			TElementalBoxStateTarget.IElementalBoxStatePlayerTarget => IElementalBoxStatePlayerTargetVerify.Verify(verifier, tablePos), 
			TElementalBoxStateTarget.IElementalBoxStateSpecifiedTarget => IElementalBoxStateSpecifiedTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
