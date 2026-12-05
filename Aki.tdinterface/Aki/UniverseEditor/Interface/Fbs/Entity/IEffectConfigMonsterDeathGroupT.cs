using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEffectConfigMonsterDeathGroupT
{
	public EEffectConfigType Type { get; set; }

	public List<IMonsterTagDeathEffectDataT> EffectGroup { get; set; }

	public IEffectConfigMonsterDeathGroupT()
	{
		Type = EEffectConfigType.Death;
		EffectGroup = null;
	}
}
