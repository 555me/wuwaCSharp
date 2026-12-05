using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILongPressInteractStyleCoreFix : ILongPressInteractStyleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILongPressInteractStyleCoreFix Instance;

	public override ELongPressInteractStyle Type => (ELongPressInteractStyle)Instance.Type;

	public static ILongPressInteractStyleCoreFix Create(Aki.UniverseEditor.Interface.Fbs.Action.ILongPressInteractStyleCoreFix? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILongPressInteractStyleCoreFix
		{
			Instance = instance.Value
		};
	}
}
