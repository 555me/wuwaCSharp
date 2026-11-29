using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSwitchEffectStateEffectTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSwitchEffectStateEffectType)typeId switch
		{
			TSwitchEffectStateEffectType.ISwitchScreenEffectState => ISwitchScreenEffectStateVerify.Verify(verifier, tablePos), 
			TSwitchEffectStateEffectType.ISwitchTrailChainEffectState => ISwitchTrailChainEffectStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
