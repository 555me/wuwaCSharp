using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILongPressInteractStyleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILongPressInteractStyleConfig Instance;

	public virtual ELongPressInteractStyle Type => (ELongPressInteractStyle)Instance.Type;

	public static ILongPressInteractStyleConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILongPressInteractStyleConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILongPressInteractStyleConfig
		{
			Instance = instance.Value
		};
	}
}
