using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IItemInspectFinishEffectT
{
	public List<TInteractEffectUnion> EffectList { get; set; }

	public float ProtectTime { get; set; }

	public byte NullMask { get; set; }

	public IItemInspectFinishEffectT()
	{
		EffectList = null;
		ProtectTime = 0f;
		NullMask = 0;
	}
}
