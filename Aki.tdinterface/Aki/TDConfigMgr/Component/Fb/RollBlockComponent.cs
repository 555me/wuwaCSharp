using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class RollBlockComponent : IComponentBase
{
	private IRollBlockComponent Instance;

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

	public static RollBlockComponent Create(IRollBlockComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RollBlockComponent
		{
			Instance = instance.Value
		};
	}
}
