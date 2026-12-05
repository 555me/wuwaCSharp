using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IRangeConstraint_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRangeConstraint_Union)typeId switch
		{
			IRangeConstraint_Union.IRangeConstraint => IRangeConstraintVerify.Verify(verifier, tablePos), 
			IRangeConstraint_Union.ISearchSpawnMonsterPoint => ISearchSpawnMonsterPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
