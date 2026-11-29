using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class INpcLookAtTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INpcLookAtTypeBase_Union)typeId switch
		{
			INpcLookAtTypeBase_Union.INpcLookAtTypeBase => INpcLookAtTypeBaseVerify.Verify(verifier, tablePos), 
			INpcLookAtTypeBase_Union.INpcLookAtPlayer => INpcLookAtPlayerVerify.Verify(verifier, tablePos), 
			INpcLookAtTypeBase_Union.INpcLookAtEntity => INpcLookAtEntityVerify.Verify(verifier, tablePos), 
			INpcLookAtTypeBase_Union.INpcLookAtPosition => INpcLookAtPositionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
