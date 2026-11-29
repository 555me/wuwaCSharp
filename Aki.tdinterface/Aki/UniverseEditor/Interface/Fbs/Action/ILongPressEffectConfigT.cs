using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILongPressEffectConfigT
{
	public string CameraShakeBpPath { get; set; }

	public string LongPressSound { get; set; }

	public IGamePadInteractVibrationT GamePadVibration { get; set; }

	public string LongPressScreenEffect { get; set; }

	public List<string> PlayEffects { get; set; }

	public byte NullMask { get; set; }

	public ILongPressEffectConfigT()
	{
		CameraShakeBpPath = null;
		LongPressSound = null;
		GamePadVibration = null;
		LongPressScreenEffect = null;
		PlayEffects = null;
		NullMask = 0;
	}
}
