using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechascoutDragTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechascoutDragTypeBase Instance;

	public virtual EMechascoutDragType Type => (EMechascoutDragType)Instance.Type;

	public static IMechascoutDragTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechascoutDragTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechascoutDragTypeBase
		{
			Instance = instance.Value
		};
	}
}
