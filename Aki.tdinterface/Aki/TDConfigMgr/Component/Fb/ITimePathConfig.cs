using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimePathConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimePathConfig Instance;

	public virtual float TotalTime => Instance.TotalTime;

	public virtual string TimePathCurve => Instance.TimePathCurve;

	public static ITimePathConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimePathConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimePathConfig
		{
			Instance = instance.Value
		};
	}
}
