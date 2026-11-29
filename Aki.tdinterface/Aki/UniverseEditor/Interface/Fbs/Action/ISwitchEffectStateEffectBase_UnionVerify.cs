using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISwitchEffectStateEffectBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISwitchEffectStateEffectBase_Union)typeId switch
		{
			ISwitchEffectStateEffectBase_Union.ISwitchEffectStateEffectBase => ISwitchEffectStateEffectBaseVerify.Verify(verifier, tablePos), 
			ISwitchEffectStateEffectBase_Union.ISwitchScreenEffectState => ISwitchScreenEffectStateVerify.Verify(verifier, tablePos), 
			ISwitchEffectStateEffectBase_Union.ISwitchTrailChainEffectState => ISwitchTrailChainEffectStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
