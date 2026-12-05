using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMoveSceneItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMoveSceneItemType Instance;

	public virtual EMoveSceneItemType Type => (EMoveSceneItemType)Instance.Type;

	public static IMoveSceneItemType Create(Aki.UniverseEditor.Interface.Fbs.Action.IMoveSceneItemType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMoveSceneItemType
		{
			Instance = instance.Value
		};
	}
}
