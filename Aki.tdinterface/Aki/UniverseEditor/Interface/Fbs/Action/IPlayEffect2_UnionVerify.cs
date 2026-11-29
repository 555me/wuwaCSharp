using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPlayEffect2_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPlayEffect2_Union)typeId switch
		{
			IPlayEffect2_Union.IPlayEffect2 => IPlayEffect2Verify.Verify(verifier, tablePos), 
			IPlayEffect2_Union.IPlayCommonEffect => IPlayCommonEffectVerify.Verify(verifier, tablePos), 
			IPlayEffect2_Union.IPlayScreenEffect => IPlayScreenEffectVerify.Verify(verifier, tablePos), 
			IPlayEffect2_Union.ISwitchEffectState => ISwitchEffectStateVerify.Verify(verifier, tablePos), 
			IPlayEffect2_Union.IPlayDissolveEffect => IPlayDissolveEffectVerify.Verify(verifier, tablePos), 
			IPlayEffect2_Union.IPlayMpcEffect => IPlayMpcEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
