using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class InteractGearComponent : IComponentBase
{
	private IInteractGearComponent Instance;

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

	public virtual float NormalPrepareTime => Instance.NormalPrepareTime;

	public virtual float ActivePrepareTime => Instance.ActivePrepareTime;

	public static InteractGearComponent Create(IInteractGearComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new InteractGearComponent
		{
			Instance = instance.Value
		};
	}
}
