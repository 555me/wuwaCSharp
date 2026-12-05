using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILimitPlayerOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerOption Instance;

	public virtual ELimitPlayOperation Type => (ELimitPlayOperation)Instance.Type;

	public static ILimitPlayerOption Create(Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILimitPlayerOption
		{
			Instance = instance.Value
		};
	}
}
