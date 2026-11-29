using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDelayRemoveType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDelayRemoveType_Union)typeId switch
		{
			IDelayRemoveType_Union.IDelayRemoveType => IDelayRemoveTypeVerify.Verify(verifier, tablePos), 
			IDelayRemoveType_Union.IDelayRemoveAfterSkillFinish => IDelayRemoveAfterSkillFinishVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
