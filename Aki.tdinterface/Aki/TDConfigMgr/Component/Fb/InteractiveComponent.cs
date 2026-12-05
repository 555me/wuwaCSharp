using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class InteractiveComponent : IComponentBase
{
	private IInteractiveComponent Instance;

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

	public virtual string Content => Instance.Content;

	public virtual string Icon => Instance.Icon;

	public static InteractiveComponent Create(IInteractiveComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new InteractiveComponent
		{
			Instance = instance.Value
		};
	}
}
