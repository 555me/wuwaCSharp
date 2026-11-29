using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IMechCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMechCondition_Union)typeId switch
		{
			IMechCondition_Union.IMechCondition => IMechConditionVerify.Verify(verifier, tablePos), 
			IMechCondition_Union.ICheckPlayerInMech => ICheckPlayerInMechVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
