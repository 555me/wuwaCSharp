using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkEffectStopT
{
	public ETalkEffectActionType Type { get; set; }

	public List<string> EffectKeys { get; set; }

	public float DelayTime { get; set; }

	public bool ImmediatelyDestroy { get; set; }

	public byte NullMask { get; set; }

	public ITalkEffectStopT()
	{
		Type = ETalkEffectActionType.Play;
		EffectKeys = null;
		DelayTime = 0f;
		ImmediatelyDestroy = false;
		NullMask = 0;
	}
}
