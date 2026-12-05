using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class CombatComponent : IComponentBase
{
	private ICombatComponent Instance;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public static CombatComponent Create(ICombatComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CombatComponent
		{
			Instance = instance.Value
		};
	}
}
