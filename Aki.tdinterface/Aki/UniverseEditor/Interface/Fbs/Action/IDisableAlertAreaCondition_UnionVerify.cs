using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDisableAlertAreaCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDisableAlertAreaCondition_Union)typeId switch
		{
			IDisableAlertAreaCondition_Union.IDisableAlertAreaCondition => IDisableAlertAreaConditionVerify.Verify(verifier, tablePos), 
			IDisableAlertAreaCondition_Union.IDisableAlertAreaDungeonCondition => IDisableAlertAreaDungeonConditionVerify.Verify(verifier, tablePos), 
			IDisableAlertAreaCondition_Union.IDisableAlertAreaQuestCondition => IDisableAlertAreaQuestConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
