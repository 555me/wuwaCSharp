using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExecuteTagT
{
	public EInteractEffectType Type { get; set; }

	public float DelayTime { get; set; }

	public List<int> Tags { get; set; }

	public byte NullMask { get; set; }

	public IExecuteTagT()
	{
		Type = EInteractEffectType.ModifyTipText;
		DelayTime = 0f;
		Tags = null;
		NullMask = 0;
	}
}
