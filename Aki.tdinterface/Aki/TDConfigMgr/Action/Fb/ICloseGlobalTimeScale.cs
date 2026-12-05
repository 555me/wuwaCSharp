using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICloseGlobalTimeScale : ISetGlobalTimeScaleType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICloseGlobalTimeScale Instance;

	public override ESetTimeScaleType Type => (ESetTimeScaleType)Instance.Type;

	public virtual ETimeScaleCloseSource? TimeScaleCloseSource
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (ETimeScaleCloseSource)Instance.TimeScaleCloseSource;
		}
	}

	public static ICloseGlobalTimeScale Create(Aki.UniverseEditor.Interface.Fbs.Action.ICloseGlobalTimeScale? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICloseGlobalTimeScale
		{
			Instance = instance.Value
		};
	}
}
