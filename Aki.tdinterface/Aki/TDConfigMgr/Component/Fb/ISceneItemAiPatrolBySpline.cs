using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneItemAiPatrolBySpline : ISceneItemAiPatrolType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemAiPatrolBySpline Instance;

	public override ESceneItemAiPatrolType Type => (ESceneItemAiPatrolType)Instance.Type;

	public virtual int Spline => Instance.Spline;

	public static ISceneItemAiPatrolBySpline Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemAiPatrolBySpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneItemAiPatrolBySpline
		{
			Instance = instance.Value
		};
	}
}
