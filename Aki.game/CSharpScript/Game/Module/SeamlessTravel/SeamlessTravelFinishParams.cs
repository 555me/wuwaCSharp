using Aki.Protocol;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.SeamlessTravel;

public class SeamlessTravelFinishParams
{
	public bool NotStopScreenEffect;

	public int ScreenEffectExtraState = -1;

	public void ParseFinishParamsByProto(SeamlessTeleportFinishConfigPb config)
	{
		NotStopScreenEffect = config.IsNotStopScreenEffect;
		ScreenEffectExtraState = config.EffectExtraState;
	}

	public void ParseFinishParamsByConfig(ISeamlessTeleportFinishConfig config)
	{
		NotStopScreenEffect = config.IsNotStopScreenEffect == true;
		ScreenEffectExtraState = config.EffectExtraState ?? (-1);
	}
}
