using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRotateSceneItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRotateSceneItemType Instance;

	public virtual ERotateSceneItemType Type => (ERotateSceneItemType)Instance.Type;

	public static IRotateSceneItemType Create(Aki.UniverseEditor.Interface.Fbs.Action.IRotateSceneItemType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRotateSceneItemType
		{
			Instance = instance.Value
		};
	}
}
