using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SunSpiritLauncherComponent : IComponentBase
{
	private ISunSpiritLauncherComponent Instance;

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

	public virtual int AreaId => Instance.AreaId;

	public virtual int NeedsCount => Instance.NeedsCount;

	public virtual int SunSpiritGearId => Instance.SunSpiritGearId;

	public static SunSpiritLauncherComponent Create(ISunSpiritLauncherComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SunSpiritLauncherComponent
		{
			Instance = instance.Value
		};
	}
}
