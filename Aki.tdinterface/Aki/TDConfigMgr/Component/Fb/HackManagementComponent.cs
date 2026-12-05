using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class HackManagementComponent : IComponentBase
{
	private IHackManagementComponent Instance;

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

	public virtual int MaxHackingCount => Instance.MaxHackingCount;

	public virtual float ValidDistance => Instance.ValidDistance;

	public static HackManagementComponent Create(IHackManagementComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new HackManagementComponent
		{
			Instance = instance.Value
		};
	}
}
