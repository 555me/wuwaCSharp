using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class UnUseComponent : IComponentBase
{
	private IUnUseComponent Instance;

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

	public static UnUseComponent Create(IUnUseComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new UnUseComponent
		{
			Instance = instance.Value
		};
	}
}
