using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SimpleCombatComponent : IComponentBase
{
	private ISimpleCombatComponent Instance;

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

	public virtual int Id => Instance.Id;

	public static SimpleCombatComponent Create(ISimpleCombatComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SimpleCombatComponent
		{
			Instance = instance.Value
		};
	}
}
