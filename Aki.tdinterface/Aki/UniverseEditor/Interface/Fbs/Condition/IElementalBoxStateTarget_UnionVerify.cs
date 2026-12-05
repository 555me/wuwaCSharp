using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IElementalBoxStateTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IElementalBoxStateTarget_Union)typeId switch
		{
			IElementalBoxStateTarget_Union.IElementalBoxStateTarget => IElementalBoxStateTargetVerify.Verify(verifier, tablePos), 
			IElementalBoxStateTarget_Union.IElementalBoxStatePlayerTarget => IElementalBoxStatePlayerTargetVerify.Verify(verifier, tablePos), 
			IElementalBoxStateTarget_Union.IElementalBoxStateFoundationTarget => IElementalBoxStateFoundationTargetVerify.Verify(verifier, tablePos), 
			IElementalBoxStateTarget_Union.IElementalBoxStateFoundationSelfTarget => IElementalBoxStateFoundationSelfTargetVerify.Verify(verifier, tablePos), 
			IElementalBoxStateTarget_Union.IElementalBoxStateSpecifiedTarget => IElementalBoxStateSpecifiedTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
