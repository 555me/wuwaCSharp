using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class RollBlockItemComponent : IComponentBase
{
	private IRollBlockItemComponent Instance;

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

	public static RollBlockItemComponent Create(IRollBlockItemComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RollBlockItemComponent
		{
			Instance = instance.Value
		};
	}
}
