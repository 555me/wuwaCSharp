using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TChangeElementalBoxStateTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TChangeElementalBoxStateTarget)typeId switch
		{
			TChangeElementalBoxStateTarget.IChangeElementalBoxStatePlayerTarget => IChangeElementalBoxStatePlayerTargetVerify.Verify(verifier, tablePos), 
			TChangeElementalBoxStateTarget.IChangeElementalBoxStateTargetBoxId => IChangeElementalBoxStateTargetBoxIdVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
