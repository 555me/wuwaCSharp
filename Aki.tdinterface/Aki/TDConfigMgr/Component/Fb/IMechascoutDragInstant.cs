using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechascoutDragInstant : IMechascoutDragTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechascoutDragInstant Instance;

	public override EMechascoutDragType Type => (EMechascoutDragType)Instance.Type;

	public static IMechascoutDragInstant Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechascoutDragInstant? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechascoutDragInstant
		{
			Instance = instance.Value
		};
	}
}
