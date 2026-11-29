using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class AirPassageComponent : IComponentBase
{
	private IAirPassageComponent Instance;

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

	public static AirPassageComponent Create(IAirPassageComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AirPassageComponent
		{
			Instance = instance.Value
		};
	}
}
