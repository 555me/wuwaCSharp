using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechascoutDragLongPress : IMechascoutDragTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechascoutDragLongPress Instance;

	public override EMechascoutDragType Type => (EMechascoutDragType)Instance.Type;

	public virtual float LongPressDuration => Instance.LongPressDuration;

	public static IMechascoutDragLongPress Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechascoutDragLongPress? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechascoutDragLongPress
		{
			Instance = instance.Value
		};
	}
}
