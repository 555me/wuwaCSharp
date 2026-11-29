using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonBtContext : IVarContext
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtContext Instance;

	public override EVarContext Type => (EVarContext)Instance.Type;

	public virtual int Id => Instance.Id;

	public static ICommonBtContext Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonBtContext
		{
			Instance = instance.Value
		};
	}
}
