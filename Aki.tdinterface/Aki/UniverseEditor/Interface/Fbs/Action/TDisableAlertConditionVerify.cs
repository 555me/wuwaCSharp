using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TDisableAlertConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TDisableAlertCondition)typeId switch
		{
			TDisableAlertCondition.IDisableAlertAreaDungeonCondition => IDisableAlertAreaDungeonConditionVerify.Verify(verifier, tablePos), 
			TDisableAlertCondition.IDisableAlertAreaQuestCondition => IDisableAlertAreaQuestConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
