using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneItemAiPatrolByGameTime : ISceneItemAiPatrolType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemAiPatrolByGameTime Instance;

	public override ESceneItemAiPatrolType Type => (ESceneItemAiPatrolType)Instance.Type;

	public virtual int Spline => Instance.Spline;

	public static ISceneItemAiPatrolByGameTime Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemAiPatrolByGameTime? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneItemAiPatrolByGameTime
		{
			Instance = instance.Value
		};
	}
}
