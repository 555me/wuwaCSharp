using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TRecallConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRecallCondition)typeId switch
		{
			TRecallCondition.IRecallConditionByEntityType => IRecallConditionByEntityTypeVerify.Verify(verifier, tablePos), 
			TRecallCondition.IRecallConditionByGroup => IRecallConditionByGroupVerify.Verify(verifier, tablePos), 
			TRecallCondition.IRecallConditionByTemplate => IRecallConditionByTemplateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
