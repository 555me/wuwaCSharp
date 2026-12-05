using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILongPressInteractStyleConfigDefault : ILongPressInteractStyleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILongPressInteractStyleConfigDefault Instance;

	public override ELongPressInteractStyle Type => (ELongPressInteractStyle)Instance.Type;

	public static ILongPressInteractStyleConfigDefault Create(Aki.UniverseEditor.Interface.Fbs.Action.ILongPressInteractStyleConfigDefault? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILongPressInteractStyleConfigDefault
		{
			Instance = instance.Value
		};
	}
}
