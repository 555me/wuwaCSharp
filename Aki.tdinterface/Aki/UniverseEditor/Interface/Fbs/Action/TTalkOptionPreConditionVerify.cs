using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTalkOptionPreConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTalkOptionPreCondition)typeId switch
		{
			TTalkOptionPreCondition.ITalkOptionCondition => ITalkOptionConditionVerify.Verify(verifier, tablePos), 
			TTalkOptionPreCondition.ITalkOptionFirstSelect => ITalkOptionFirstSelectVerify.Verify(verifier, tablePos), 
			TTalkOptionPreCondition.ITalkOptionPreOption => ITalkOptionPreOptionVerify.Verify(verifier, tablePos), 
			TTalkOptionPreCondition.ITalkOptionSystemCondition => ITalkOptionSystemConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
