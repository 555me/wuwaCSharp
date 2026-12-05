using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IToggleDragActorPlayDisable : IToggleDragActorPlayType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IToggleDragActorPlayDisable Instance;

	public override EToggleDragActorPlayType Type => (EToggleDragActorPlayType)Instance.Type;

	public static IToggleDragActorPlayDisable Create(Aki.UniverseEditor.Interface.Fbs.Action.IToggleDragActorPlayDisable? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IToggleDragActorPlayDisable
		{
			Instance = instance.Value
		};
	}
}
