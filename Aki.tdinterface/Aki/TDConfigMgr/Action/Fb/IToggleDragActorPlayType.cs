using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IToggleDragActorPlayType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IToggleDragActorPlayType Instance;

	public virtual EToggleDragActorPlayType Type => (EToggleDragActorPlayType)Instance.Type;

	public static IToggleDragActorPlayType Create(Aki.UniverseEditor.Interface.Fbs.Action.IToggleDragActorPlayType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IToggleDragActorPlayType
		{
			Instance = instance.Value
		};
	}
}
