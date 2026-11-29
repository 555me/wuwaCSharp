using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITalkOptionPreConditionBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITalkOptionPreConditionBase_Union)typeId switch
		{
			ITalkOptionPreConditionBase_Union.ITalkOptionPreConditionBase => ITalkOptionPreConditionBaseVerify.Verify(verifier, tablePos), 
			ITalkOptionPreConditionBase_Union.ITalkOptionPreOption => ITalkOptionPreOptionVerify.Verify(verifier, tablePos), 
			ITalkOptionPreConditionBase_Union.ITalkOptionCondition => ITalkOptionConditionVerify.Verify(verifier, tablePos), 
			ITalkOptionPreConditionBase_Union.ITalkOptionFirstSelect => ITalkOptionFirstSelectVerify.Verify(verifier, tablePos), 
			ITalkOptionPreConditionBase_Union.ITalkOptionSystemCondition => ITalkOptionSystemConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
