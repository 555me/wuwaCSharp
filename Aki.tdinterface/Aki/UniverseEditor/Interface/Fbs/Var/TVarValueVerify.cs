using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class TVarValueVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVarValue)typeId switch
		{
			TVarValue.BooleanValue => BooleanValueVerify.Verify(verifier, tablePos), 
			TVarValue.IntValue => IntValueVerify.Verify(verifier, tablePos), 
			TVarValue.FloatValue => FloatValueVerify.Verify(verifier, tablePos), 
			TVarValue.StringValue => StringValueVerify.Verify(verifier, tablePos), 
			TVarValue.QuestStateValue => QuestStateValueVerify.Verify(verifier, tablePos), 
			TVarValue.EntityValue => EntityValueVerify.Verify(verifier, tablePos), 
			TVarValue.QuestValue => QuestValueVerify.Verify(verifier, tablePos), 
			TVarValue.PrefabValue => PrefabValueVerify.Verify(verifier, tablePos), 
			TVarValue.TransformValue => TransformValueVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
