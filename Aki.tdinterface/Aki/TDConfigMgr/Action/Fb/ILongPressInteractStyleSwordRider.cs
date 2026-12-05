using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILongPressInteractStyleSwordRider : ILongPressInteractStyleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILongPressInteractStyleSwordRider Instance;

	public override ELongPressInteractStyle Type => (ELongPressInteractStyle)Instance.Type;

	public static ILongPressInteractStyleSwordRider Create(Aki.UniverseEditor.Interface.Fbs.Action.ILongPressInteractStyleSwordRider? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILongPressInteractStyleSwordRider
		{
			Instance = instance.Value
		};
	}
}
