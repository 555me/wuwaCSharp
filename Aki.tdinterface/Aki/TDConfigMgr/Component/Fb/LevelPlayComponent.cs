using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class LevelPlayComponent : IComponentBase
{
	private ILevelPlayComponent Instance;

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

	public virtual int LevelPlayId => Instance.LevelPlayId;

	public static LevelPlayComponent Create(ILevelPlayComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new LevelPlayComponent
		{
			Instance = instance.Value
		};
	}
}
