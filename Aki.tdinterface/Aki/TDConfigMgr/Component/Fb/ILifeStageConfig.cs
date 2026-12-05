using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILifeStageConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILifeStageConfig Instance;

	public virtual float? PerformDuration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PerformDuration;
		}
	}

	public static ILifeStageConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ILifeStageConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILifeStageConfig
		{
			Instance = instance.Value
		};
	}
}
