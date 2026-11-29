using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITalkEffectActionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITalkEffectActionType_Union)typeId switch
		{
			ITalkEffectActionType_Union.ITalkEffectActionType => ITalkEffectActionTypeVerify.Verify(verifier, tablePos), 
			ITalkEffectActionType_Union.ITalkEffectPlay => ITalkEffectPlayVerify.Verify(verifier, tablePos), 
			ITalkEffectActionType_Union.ITalkEffectStop => ITalkEffectStopVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
