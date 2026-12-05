using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILimitPlayerCamera : ILimitPlayerOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerCamera Instance;

	public override ELimitPlayOperation Type => (ELimitPlayOperation)Instance.Type;

	public static ILimitPlayerCamera Create(Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerCamera? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILimitPlayerCamera
		{
			Instance = instance.Value
		};
	}
}
