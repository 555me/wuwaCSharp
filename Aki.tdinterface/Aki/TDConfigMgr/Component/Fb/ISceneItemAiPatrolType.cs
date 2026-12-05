using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneItemAiPatrolType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemAiPatrolType Instance;

	public virtual ESceneItemAiPatrolType Type => (ESceneItemAiPatrolType)Instance.Type;

	public static ISceneItemAiPatrolType Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemAiPatrolType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneItemAiPatrolType
		{
			Instance = instance.Value
		};
	}
}
