using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ILongPressEffectConfig_SetValue
{
	public string? CameraShakeBpPath;

	public string? LongPressSound;

	public IGamePadInteractVibration? GamePadVibration;

	public string? LongPressScreenEffect;

	public List<string>? PlayEffects;
}
