using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IChangeElementalBoxStateTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IChangeElementalBoxStateTarget_Union)typeId switch
		{
			IChangeElementalBoxStateTarget_Union.IChangeElementalBoxStateTarget => IChangeElementalBoxStateTargetVerify.Verify(verifier, tablePos), 
			IChangeElementalBoxStateTarget_Union.IChangeElementalBoxStatePlayerTarget => IChangeElementalBoxStatePlayerTargetVerify.Verify(verifier, tablePos), 
			IChangeElementalBoxStateTarget_Union.IChangeElementalBoxStateTargetBoxId => IChangeElementalBoxStateTargetBoxIdVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
