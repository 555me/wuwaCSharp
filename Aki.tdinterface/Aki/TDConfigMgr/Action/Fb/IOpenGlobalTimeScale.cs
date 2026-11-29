using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOpenGlobalTimeScale : ISetGlobalTimeScaleType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOpenGlobalTimeScale Instance;

	public override ESetTimeScaleType Type => (ESetTimeScaleType)Instance.Type;

	public virtual float TimeScale => Instance.TimeScale;

	public virtual float Duration => Instance.Duration;

	public static IOpenGlobalTimeScale Create(Aki.UniverseEditor.Interface.Fbs.Action.IOpenGlobalTimeScale? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOpenGlobalTimeScale
		{
			Instance = instance.Value
		};
	}
}
