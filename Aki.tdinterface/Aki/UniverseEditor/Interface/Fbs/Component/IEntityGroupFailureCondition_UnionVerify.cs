using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IEntityGroupFailureCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEntityGroupFailureCondition_Union)typeId switch
		{
			IEntityGroupFailureCondition_Union.IEntityGroupFailureCondition => IEntityGroupFailureConditionVerify.Verify(verifier, tablePos), 
			IEntityGroupFailureCondition_Union.IEntityGroupFailureSequentialState => IEntityGroupFailureSequentialStateVerify.Verify(verifier, tablePos), 
			IEntityGroupFailureCondition_Union.IEntityGroupFailureArbitraryState => IEntityGroupFailureArbitraryStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
