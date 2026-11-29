using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IPhoneMessageProgressTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPhoneMessageProgressTypeBase_Union)typeId switch
		{
			IPhoneMessageProgressTypeBase_Union.IPhoneMessageProgressTypeBase => IPhoneMessageProgressTypeBaseVerify.Verify(verifier, tablePos), 
			IPhoneMessageProgressTypeBase_Union.ICompleteMessageQuestCondition => ICompleteMessageQuestConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
