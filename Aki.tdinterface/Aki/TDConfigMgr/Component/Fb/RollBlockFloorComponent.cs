using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class RollBlockFloorComponent : IComponentBase
{
	private IRollBlockFloorComponent Instance;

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

	public static RollBlockFloorComponent Create(IRollBlockFloorComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RollBlockFloorComponent
		{
			Instance = instance.Value
		};
	}
}
