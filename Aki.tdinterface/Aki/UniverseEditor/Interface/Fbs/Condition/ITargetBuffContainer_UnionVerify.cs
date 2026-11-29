using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ITargetBuffContainer_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITargetBuffContainer_Union)typeId switch
		{
			ITargetBuffContainer_Union.ITargetBuffContainer => ITargetBuffContainerVerify.Verify(verifier, tablePos), 
			ITargetBuffContainer_Union.IMonsterBuffContainer => IMonsterBuffContainerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
