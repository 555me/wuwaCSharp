using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILimitPlayerBlockAll : ILimitPlayerOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerBlockAll Instance;

	public override ELimitPlayOperation Type => (ELimitPlayOperation)Instance.Type;

	public static ILimitPlayerBlockAll Create(Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerBlockAll? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILimitPlayerBlockAll
		{
			Instance = instance.Value
		};
	}
}
