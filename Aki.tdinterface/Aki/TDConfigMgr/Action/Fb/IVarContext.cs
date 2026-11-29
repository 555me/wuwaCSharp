using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVarContext
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVarContext Instance;

	public virtual EVarContext Type => (EVarContext)Instance.Type;

	public static IVarContext Create(Aki.UniverseEditor.Interface.Fbs.Action.IVarContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVarContext
		{
			Instance = instance.Value
		};
	}
}
