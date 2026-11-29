using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TEntityGroupFailureConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEntityGroupFailureCondition)typeId switch
		{
			TEntityGroupFailureCondition.IEntityGroupFailureArbitraryState => IEntityGroupFailureArbitraryStateVerify.Verify(verifier, tablePos), 
			TEntityGroupFailureCondition.IEntityGroupFailureSequentialState => IEntityGroupFailureSequentialStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
