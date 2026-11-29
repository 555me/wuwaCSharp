using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneItemInhalation : IInhalationPerformanceType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemInhalation Instance;

	public override EInhalationPerformanceType Type => (EInhalationPerformanceType)Instance.Type;

	public static ISceneItemInhalation Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemInhalation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneItemInhalation
		{
			Instance = instance.Value
		};
	}
}
