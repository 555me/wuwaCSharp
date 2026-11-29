using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITalkOptionConditionSystemConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITalkOptionConditionSystemConfigBase_Union)typeId switch
		{
			ITalkOptionConditionSystemConfigBase_Union.ITalkOptionConditionSystemConfigBase => ITalkOptionConditionSystemConfigBaseVerify.Verify(verifier, tablePos), 
			ITalkOptionConditionSystemConfigBase_Union.ITalkOptionConditionSolarSchool => ITalkOptionConditionSolarSchoolVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
