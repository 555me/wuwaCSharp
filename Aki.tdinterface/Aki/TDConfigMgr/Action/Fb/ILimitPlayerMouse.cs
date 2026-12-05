using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILimitPlayerMouse : ILimitPlayerOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerMouse Instance;

	public override ELimitPlayOperation Type => (ELimitPlayOperation)Instance.Type;

	public static ILimitPlayerMouse Create(Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerMouse? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILimitPlayerMouse
		{
			Instance = instance.Value
		};
	}
}
