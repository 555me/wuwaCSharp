using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TPlayEffect2TypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPlayEffect2Type)typeId switch
		{
			TPlayEffect2Type.IPlayCommonEffect => IPlayCommonEffectVerify.Verify(verifier, tablePos), 
			TPlayEffect2Type.IPlayDissolveEffect => IPlayDissolveEffectVerify.Verify(verifier, tablePos), 
			TPlayEffect2Type.IPlayMpcEffect => IPlayMpcEffectVerify.Verify(verifier, tablePos), 
			TPlayEffect2Type.IPlayScreenEffect => IPlayScreenEffectVerify.Verify(verifier, tablePos), 
			TPlayEffect2Type.ISwitchEffectState => ISwitchEffectStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
