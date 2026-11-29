using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTalkEffectActionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTalkEffectAction)typeId switch
		{
			TTalkEffectAction.ITalkEffectPlay => ITalkEffectPlayVerify.Verify(verifier, tablePos), 
			TTalkEffectAction.ITalkEffectStop => ITalkEffectStopVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
