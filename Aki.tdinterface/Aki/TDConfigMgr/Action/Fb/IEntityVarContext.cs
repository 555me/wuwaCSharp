using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEntityVarContext : IVarContext
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEntityVarContext Instance;

	public override EVarContext Type => (EVarContext)Instance.Type;

	public virtual int Id => Instance.Id;

	public virtual EEntityVarMatchType? MatchType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EEntityVarMatchType)Instance.MatchType;
		}
	}

	public static IEntityVarContext Create(Aki.UniverseEditor.Interface.Fbs.Action.IEntityVarContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityVarContext
		{
			Instance = instance.Value
		};
	}
}
