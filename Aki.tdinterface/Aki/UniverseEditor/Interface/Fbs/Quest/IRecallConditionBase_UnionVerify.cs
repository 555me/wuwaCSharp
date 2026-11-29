using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IRecallConditionBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRecallConditionBase_Union)typeId switch
		{
			IRecallConditionBase_Union.IRecallConditionBase => IRecallConditionBaseVerify.Verify(verifier, tablePos), 
			IRecallConditionBase_Union.IRecallConditionByEntityType => IRecallConditionByEntityTypeVerify.Verify(verifier, tablePos), 
			IRecallConditionBase_Union.IRecallConditionByTemplate => IRecallConditionByTemplateVerify.Verify(verifier, tablePos), 
			IRecallConditionBase_Union.IRecallConditionByGroup => IRecallConditionByGroupVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
